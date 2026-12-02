using Microsoft.AspNetCore.Mvc;
using portfolio.Data;
using portfolio.Models;
using System.Text.RegularExpressions;
using Npgsql;

namespace portfolio.Controllers;

public class ProjectsController : Controller
{
    private readonly ProjectRepository _projectRepository;
    private readonly CourseRepository _courseRepository;
    private readonly ProjectImageRepository _imageRepository;
    private readonly NpgsqlDataSource _dataSource;

    private static readonly Regex UrlRegex = new(
        @"^https?://[^\s/$.?#].[^\s]*$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ImageUrlRegex = new(
        @"^https?://[^\s]+\.(jpg|jpeg|png|gif|webp|svg)$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public ProjectsController(
        ProjectRepository projectRepository,
        CourseRepository courseRepository,
        ProjectImageRepository imageRepository,
        NpgsqlDataSource dataSource)
    {
        _projectRepository = projectRepository;
        _courseRepository = courseRepository;
        _imageRepository = imageRepository;
        _dataSource = dataSource;
    }

    // Viewer side
    public async Task<IActionResult> Details(long id)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        var course = await _courseRepository.GetByIdAsync(project.CourseId);
        var images = await _imageRepository.GetByProjectIdAsync(id);

        ViewBag.Course = course;
        ViewBag.Images = images;

        return View(project);
    }

    // Editor side
    public async Task<IActionResult> Create()
    {
        var courses = await _courseRepository.GetAllAsync();
        ViewBag.Courses = courses;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProjectCreateEditViewModel model)
    {
        // Server-side validation
        if (!ModelState.IsValid)
        {
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses;
            return View(model);
        }

        // Validate image URLs
        var validationError = ValidateImageUrls(model.ImageUrlsText);
        if (!string.IsNullOrEmpty(validationError))
        {
            ModelState.AddModelError("ImageUrlsText", validationError);
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses;
            return View(model);
        }

        // Validate video URL if provided
        if (!string.IsNullOrEmpty(model.VideoUrl) && !UrlRegex.IsMatch(model.VideoUrl))
        {
            ModelState.AddModelError("VideoUrl", "Video URL must be a valid URL");
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses;
            return View(model);
        }

        // Transaction: Create project and images
        await using var connection = _dataSource.OpenConnection();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // Create project
            await using var projectCmd = connection.CreateCommand();
            projectCmd.Transaction = transaction;
            projectCmd.CommandText =
                """
                INSERT INTO portfolio.project (course_id, title, description, technologies, video_url)
                VALUES ($1, $2, $3, $4, $5)
                RETURNING project_id;
                """;

            projectCmd.Parameters.AddWithValue(model.CourseId);
            projectCmd.Parameters.AddWithValue(model.Title);
            projectCmd.Parameters.AddWithValue((object?)model.Description ?? DBNull.Value);
            projectCmd.Parameters.AddWithValue((object?)model.Technologies ?? DBNull.Value);
            projectCmd.Parameters.AddWithValue((object?)model.VideoUrl ?? DBNull.Value);

            var projectIdObj = await projectCmd.ExecuteScalarAsync();
            if (projectIdObj == null)
                throw new InvalidOperationException("Failed to create project");

            var projectId = (long)projectIdObj;

            // Create images
            var imageUrls = model.ImageUrlsText
                .Split('\n')
                .Select(u => u.Trim())
                .Where(u => !string.IsNullOrEmpty(u))
                .ToList();

            foreach (var imageUrl in imageUrls)
            {
                await using var imageCmd = connection.CreateCommand();
                imageCmd.Transaction = transaction;
                imageCmd.CommandText =
                    """
                    INSERT INTO portfolio.project_image (project_id, image_url, caption)
                    VALUES ($1, $2, $3);
                    """;

                imageCmd.Parameters.AddWithValue(projectId);
                imageCmd.Parameters.AddWithValue(imageUrl);
                imageCmd.Parameters.AddWithValue(DBNull.Value);

                await imageCmd.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
            return RedirectToAction("Details", new { id = projectId });
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "Invalid course selected.");
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses;
            return View(model);
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("ImageUrlsText", "One or more image URLs are duplicated for this project.");
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses;
            return View(model);
        }
        catch (PostgresException ex) when (ex.SqlState == "23514")
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "One or more values do not meet database constraints.");
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses;
            return View(model);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses;
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(long id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            return NotFound();

        var images = await _imageRepository.GetByProjectIdAsync(id);
        var courses = await _courseRepository.GetAllAsync();

        var model = new ProjectCreateEditViewModel
        {
            ProjectId = project.ProjectId,
            CourseId = project.CourseId,
            Title = project.Title,
            Description = project.Description,
            Technologies = project.Technologies,
            VideoUrl = project.VideoUrl,
            ImageUrlsText = string.Join("\n", images.Select(i => i.ImageUrl))
        };

        ViewBag.Courses = courses;
        ViewBag.ExistingImages = images;

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(long id, ProjectCreateEditViewModel model)
    {
        if (id != model.ProjectId)
            return BadRequest();

        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            var courses = await _courseRepository.GetAllAsync();
            var images = await _imageRepository.GetByProjectIdAsync(id);
            ViewBag.Courses = courses;
            ViewBag.ExistingImages = images;
            return View(model);
        }

        // Validate image URLs
        var validationError = ValidateImageUrls(model.ImageUrlsText);
        if (!string.IsNullOrEmpty(validationError))
        {
            ModelState.AddModelError("ImageUrlsText", validationError);
            var courses = await _courseRepository.GetAllAsync();
            var images = await _imageRepository.GetByProjectIdAsync(id);
            ViewBag.Courses = courses;
            ViewBag.ExistingImages = images;
            return View(model);
        }

        // Validate video URL if provided
        if (!string.IsNullOrEmpty(model.VideoUrl) && !UrlRegex.IsMatch(model.VideoUrl))
        {
            ModelState.AddModelError("VideoUrl", "Video URL must be a valid URL");
            var courses = await _courseRepository.GetAllAsync();
            var existingImages = await _imageRepository.GetByProjectIdAsync(id);
            ViewBag.Courses = courses;
            ViewBag.ExistingImages = existingImages;
            return View(model);
        }

        // Transaction: Update project and images
        await using var connection = _dataSource.OpenConnection();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // Update project
            await using var projectCmd = connection.CreateCommand();
            projectCmd.Transaction = transaction;
            projectCmd.CommandText =
                """
                UPDATE portfolio.project
                SET course_id = $1, title = $2, description = $3, technologies = $4, video_url = $5
                WHERE project_id = $6;
                """;

            projectCmd.Parameters.AddWithValue(model.CourseId);
            projectCmd.Parameters.AddWithValue(model.Title);
            projectCmd.Parameters.AddWithValue((object?)model.Description ?? DBNull.Value);
            projectCmd.Parameters.AddWithValue((object?)model.Technologies ?? DBNull.Value);
            projectCmd.Parameters.AddWithValue((object?)model.VideoUrl ?? DBNull.Value);
            projectCmd.Parameters.AddWithValue(id);

            await projectCmd.ExecuteNonQueryAsync();

            // Delete all existing images
            await using var deleteCmd = connection.CreateCommand();
            deleteCmd.Transaction = transaction;
            deleteCmd.CommandText = "DELETE FROM portfolio.project_image WHERE project_id = $1;";
            deleteCmd.Parameters.AddWithValue(id);
            await deleteCmd.ExecuteNonQueryAsync();

            // Create new images
            var imageUrls = model.ImageUrlsText
                .Split('\n')
                .Select(u => u.Trim())
                .Where(u => !string.IsNullOrEmpty(u))
                .ToList();

            foreach (var imageUrl in imageUrls)
            {
                await using var imageCmd = connection.CreateCommand();
                imageCmd.Transaction = transaction;
                imageCmd.CommandText =
                    """
                    INSERT INTO portfolio.project_image (project_id, image_url, caption)
                    VALUES ($1, $2, $3);
                    """;

                imageCmd.Parameters.AddWithValue(id);
                imageCmd.Parameters.AddWithValue(imageUrl);
                imageCmd.Parameters.AddWithValue(DBNull.Value);

                await imageCmd.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
            return RedirectToAction("Details", new { id });
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "Invalid course selected.");
            var courses = await _courseRepository.GetAllAsync();
            var images = await _imageRepository.GetByProjectIdAsync(id);
            ViewBag.Courses = courses;
            ViewBag.ExistingImages = images;
            return View(model);
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("ImageUrlsText", "One or more image URLs are duplicated for this project.");
            var courses = await _courseRepository.GetAllAsync();
            var images = await _imageRepository.GetByProjectIdAsync(id);
            ViewBag.Courses = courses;
            ViewBag.ExistingImages = images;
            return View(model);
        }
        catch (PostgresException ex) when (ex.SqlState == "23514")
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "One or more values do not meet database constraints.");
            var courses = await _courseRepository.GetAllAsync();
            var images = await _imageRepository.GetByProjectIdAsync(id);
            ViewBag.Courses = courses;
            ViewBag.ExistingImages = images;
            return View(model);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            var courses = await _courseRepository.GetAllAsync();
            var images = await _imageRepository.GetByProjectIdAsync(id);
            ViewBag.Courses = courses;
            ViewBag.ExistingImages = images;
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(long id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            return NotFound();

        var course = await _courseRepository.GetByIdAsync(project.CourseId);
        ViewBag.Course = course;

        return View(project);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        try
        {
            await _projectRepository.DeleteAsync(id);
            return RedirectToAction("Index", "Courses");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "An error occurred while deleting the project.");
            var project = await _projectRepository.GetByIdAsync(id);
            return View(project);
        }
    }

    private string? ValidateImageUrls(string imageUrlsText)
    {
        if (string.IsNullOrWhiteSpace(imageUrlsText))
            return "At least one image URL is required.";

        var urls = imageUrlsText
            .Split('\n')
            .Select(u => u.Trim())
            .Where(u => !string.IsNullOrEmpty(u))
            .ToList();

        if (urls.Count == 0)
            return "At least one image URL is required.";

        // Check for duplicates
        if (urls.Count != urls.Distinct().Count())
            return "Image URLs must be unique.";

        // Validate each URL
        foreach (var url in urls)
        {
            if (!ImageUrlRegex.IsMatch(url))
                return $"Invalid image URL format: {url}. URLs must end with .jpg, .jpeg, .png, .gif, .webp, or .svg";
        }

        return null;
    }
}

public class ProjectCreateEditViewModel
{
    public long ProjectId { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Course is required")]
    public long CourseId { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Title is required")]
    [System.ComponentModel.DataAnnotations.StringLength(150, MinimumLength = 2, 
        ErrorMessage = "Title must be between 2 and 150 characters")]
    public string Title { get; set; } = "";

    [System.ComponentModel.DataAnnotations.StringLength(500, 
        ErrorMessage = "Description must not exceed 500 characters")]
    public string? Description { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(250, 
        ErrorMessage = "Technologies must not exceed 250 characters")]
    public string? Technologies { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(500, 
        ErrorMessage = "Video URL must not exceed 500 characters")]
    public string? VideoUrl { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "At least one image URL is required")]
    public string ImageUrlsText { get; set; } = "";
}
