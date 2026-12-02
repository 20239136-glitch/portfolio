using portfolio.Models;
using Npgsql;

namespace portfolio.Data;

public class ProjectRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    private static Project ReadProject(NpgsqlDataReader reader)
    {
        return new Project
        {
            ProjectId = reader.GetInt64(0),
            CourseId = reader.GetInt64(1),
            Title = reader.GetString(2),
            Description = reader.IsDBNull(3) ? null : reader.GetString(3),
            Technologies = reader.IsDBNull(4) ? null : reader.GetString(4),
            VideoUrl = reader.IsDBNull(5) ? null : reader.GetString(5)
        };
    }

    public async Task<List<Project>> GetAllAsync()
    {
        var projects = new List<Project>();

        await using var cmd = _dataSource.CreateCommand(
            """
            SELECT project_id, course_id, title, description,
                   technologies, video_url
            FROM portfolio.project
            ORDER BY title;
            """);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            projects.Add(ReadProject(reader));
        }

        return projects;
    }

    public async Task<List<Project>> GetByCourseIdAsync(long courseId)
    {
        var projects = new List<Project>();

        await using var cmd = _dataSource.CreateCommand(
            """
            SELECT project_id, course_id, title, description,
                   technologies, video_url
            FROM portfolio.project
            WHERE course_id = $1
            ORDER BY title;
            """);

        cmd.Parameters.AddWithValue(courseId);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            projects.Add(ReadProject(reader));
        }

        return projects;
    }

    public async Task<Project?> GetByIdAsync(long id)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            SELECT project_id, course_id, title, description,
                   technologies, video_url
            FROM portfolio.project
            WHERE project_id = $1;
            """);

        cmd.Parameters.AddWithValue(id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return ReadProject(reader);
        }

        return null;
    }

    public async Task<long> CreateAsync(long courseId, string title, string? description, 
        string? technologies, string? videoUrl)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            INSERT INTO portfolio.project (course_id, title, description, technologies, video_url)
            VALUES ($1, $2, $3, $4, $5)
            RETURNING project_id;
            """);

        cmd.Parameters.AddWithValue(courseId);
        cmd.Parameters.AddWithValue(title);
        cmd.Parameters.AddWithValue((object?)description ?? DBNull.Value);
        cmd.Parameters.AddWithValue((object?)technologies ?? DBNull.Value);
        cmd.Parameters.AddWithValue((object?)videoUrl ?? DBNull.Value);

        var result = await cmd.ExecuteScalarAsync();
        return (long)(result ?? 0);
    }

    public async Task UpdateAsync(long id, string title, string? description, 
        string? technologies, string? videoUrl)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            UPDATE portfolio.project
            SET title = $1, description = $2, technologies = $3, video_url = $4
            WHERE project_id = $5;
            """);

        cmd.Parameters.AddWithValue(title);
        cmd.Parameters.AddWithValue((object?)description ?? DBNull.Value);
        cmd.Parameters.AddWithValue((object?)technologies ?? DBNull.Value);
        cmd.Parameters.AddWithValue((object?)videoUrl ?? DBNull.Value);
        cmd.Parameters.AddWithValue(id);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(long id)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            DELETE FROM portfolio.project
            WHERE project_id = $1;
            """);

        cmd.Parameters.AddWithValue(id);

        await cmd.ExecuteNonQueryAsync();
    }
}
