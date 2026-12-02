using Microsoft.AspNetCore.Mvc;
using portfolio.Data;
using Npgsql;

namespace portfolio.Controllers;

public class CoursesController : Controller
{
    private readonly CourseRepository _courseRepository;
    private readonly ProjectRepository _projectRepository;

    public CoursesController(
        CourseRepository courseRepository,
        ProjectRepository projectRepository)
    {
        _courseRepository = courseRepository;
        _projectRepository = projectRepository;
    }

    // Viewer side
    public async Task<IActionResult> Index()
    {
        var courses = await _courseRepository.GetAllAsync();
        return View(courses);
    }

    public async Task<IActionResult> Details(long id)
    {
        var course = await _courseRepository.GetByIdAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        var projects = await _projectRepository.GetByCourseIdAsync(id);

        ViewBag.Projects = projects;

        return View(course);
    }

    // Editor side
    public async Task<IActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Models.Course course)
    {
        if (!ModelState.IsValid)
        {
            return View(course);
        }

        try
        {
            await _courseRepository.CreateAsync(course.Code, course.Name, course.Description);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            ModelState.AddModelError("Code", "This course code already exists.");
            return View(course);
        }
        catch (PostgresException ex) when (ex.SqlState == "23514")
        {
            ModelState.AddModelError("", "Course code and name must be at least 2 characters.");
            return View(course);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            return View(course);
        }
    }

    public async Task<IActionResult> Edit(long id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(long id, Models.Course course)
    {
        if (id != course.CourseId)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            return View(course);
        }

        try
        {
            await _courseRepository.UpdateAsync(id, course.Code, course.Name, course.Description);
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            ModelState.AddModelError("Code", "This course code already exists.");
            return View(course);
        }
        catch (PostgresException ex) when (ex.SqlState == "23514")
        {
            ModelState.AddModelError("", "Course code and name must be at least 2 characters.");
            return View(course);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            return View(course);
        }
    }

    public async Task<IActionResult> Delete(long id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        try
        {
            await _courseRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "An error occurred while deleting the course.");
            var course = await _courseRepository.GetByIdAsync(id);
            return View(course);
        }
    }
}
