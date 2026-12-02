using portfolio.Models;
using Npgsql;

namespace portfolio.Data;

public class ProjectImageRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectImageRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    private static ProjectImage ReadProjectImage(NpgsqlDataReader reader)
    {
        return new ProjectImage
        {
            ProjectImageId = reader.GetInt64(0),
            ProjectId = reader.GetInt64(1),
            ImageUrl = reader.GetString(2),
            Caption = reader.IsDBNull(3) ? null : reader.GetString(3)
        };
    }

    public async Task<List<ProjectImage>> GetByProjectIdAsync(long projectId)
    {
        var images = new List<ProjectImage>();

        await using var cmd = _dataSource.CreateCommand(
            """
            SELECT project_image_id, project_id, image_url, caption
            FROM portfolio.project_image
            WHERE project_id = $1
            ORDER BY project_image_id;
            """);

        cmd.Parameters.AddWithValue(projectId);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            images.Add(ReadProjectImage(reader));
        }

        return images;
    }

    public async Task<ProjectImage?> GetByIdAsync(long id)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            SELECT project_image_id, project_id, image_url, caption
            FROM portfolio.project_image
            WHERE project_image_id = $1;
            """);

        cmd.Parameters.AddWithValue(id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return ReadProjectImage(reader);
        }

        return null;
    }

    public async Task<long> CreateAsync(long projectId, string imageUrl, string? caption)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            INSERT INTO portfolio.project_image (project_id, image_url, caption)
            VALUES ($1, $2, $3)
            RETURNING project_image_id;
            """);

        cmd.Parameters.AddWithValue(projectId);
        cmd.Parameters.AddWithValue(imageUrl);
        cmd.Parameters.AddWithValue((object?)caption ?? DBNull.Value);

        var result = await cmd.ExecuteScalarAsync();
        return (long)(result ?? 0);
    }

    public async Task UpdateAsync(long id, string imageUrl, string? caption)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            UPDATE portfolio.project_image
            SET image_url = $1, caption = $2
            WHERE project_image_id = $3;
            """);

        cmd.Parameters.AddWithValue(imageUrl);
        cmd.Parameters.AddWithValue((object?)caption ?? DBNull.Value);
        cmd.Parameters.AddWithValue(id);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(long id)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            DELETE FROM portfolio.project_image
            WHERE project_image_id = $1;
            """);

        cmd.Parameters.AddWithValue(id);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteByProjectIdAsync(long projectId)
    {
        await using var cmd = _dataSource.CreateCommand(
            """
            DELETE FROM portfolio.project_image
            WHERE project_id = $1;
            """);

        cmd.Parameters.AddWithValue(projectId);

        await cmd.ExecuteNonQueryAsync();
    }
}
