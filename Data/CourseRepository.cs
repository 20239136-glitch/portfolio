using portfolio.Models;
using Npgsql;

namespace portfolio.Data;

public class CourseRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public CourseRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    private static Course ReadCourse(NpgsqlDataReader reader)
    {
        return new Course
        {
            CourseId = reader.GetInt64(0),
            Code = reader.GetString(1),
            Name = reader.GetString(2),
            Description = reader.IsDBNull(3) ? null : reader.GetString(3)
        };
    }

    public async Task<List<Course>> GetAllAsync()
    {
        var courses = new List<Course>();

        await using var cmd = _dataSource.CreateCommand(
            """
            SELECT course_id, code, name, description
            FROM portfolio.course
            ORDER BY name;
            """);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            courses.Add(ReadCourse(reader));
        }

        return courses;
    }

    public async Task<Course?> GetByIdAsync(long id)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            SELECT course_id, code, name, description
            FROM portfolio.course
            WHERE course_id = $1;
            """);

        cmd.Parameters.AddWithValue(id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return ReadCourse(reader);
        }

        return null;
    }

    public async Task<long> CreateAsync(string code, string name, string? description)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            INSERT INTO portfolio.course (code, name, description)
            VALUES ($1, $2, $3)
            RETURNING course_id;
            """);

        cmd.Parameters.AddWithValue(code);
        cmd.Parameters.AddWithValue(name);
        cmd.Parameters.AddWithValue((object?)description ?? DBNull.Value);

        var result = await cmd.ExecuteScalarAsync();
        return (long)(result ?? 0);
    }

    public async Task UpdateAsync(long id, string code, string name, string? description)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            UPDATE portfolio.course
            SET code = $1, name = $2, description = $3
            WHERE course_id = $4;
            """);

        cmd.Parameters.AddWithValue(code);
        cmd.Parameters.AddWithValue(name);
        cmd.Parameters.AddWithValue((object?)description ?? DBNull.Value);
        cmd.Parameters.AddWithValue(id);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(long id)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            DELETE FROM portfolio.course
            WHERE course_id = $1;
            """);

        cmd.Parameters.AddWithValue(id);

        await cmd.ExecuteNonQueryAsync();
    }
}
