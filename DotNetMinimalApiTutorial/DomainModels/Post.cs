namespace DotNetMinimalApiTutorial.DomainModels;

public sealed class Post
{
  public long PostId { get; set; }

  public string Author { get; set; } = string.Empty;

  public string Title { get; set; } = string.Empty;

  public string Content { get; set; } = string.Empty;

  public DateOnly DatePosted { get; set; }
}