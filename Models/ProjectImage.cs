namespace portfolio.Models;

public class ProjectImage
{
    public long ProjectImageId { get; set; }

    public long ProjectId { get; set; }

    public string ImageUrl { get; set; } = "";

    public string? Caption { get; set; }
}
