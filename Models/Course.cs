namespace portfolio.Models;

public class Course
{
    public long CourseId { get; set; }

    public string Code { get; set; } = "";

    public string Name { get; set; } = "";

    public string? Description { get; set; }
}
