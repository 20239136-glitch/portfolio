namespace portfolio.Models;

public class Project
{
    public long ProjectId { get; set; }

    public long CourseId { get; set; }

    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public string? Technologies { get; set; }

    public string? VideoUrl { get; set; }
}
