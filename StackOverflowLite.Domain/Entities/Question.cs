namespace StackOverflowLite.Domain.Entities;

public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Score { get; set; } = 0;
    public string AuthorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();

}