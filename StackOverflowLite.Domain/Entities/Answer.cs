namespace StackOverflowLite.Domain.Entities;

public class Answer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public int Score { get; set; } = 0;
    public Guid QuestionId { get; set; }
    public string AuthorId { get; set; } = string.Empty;
    public bool IsAccepted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    public Question Question { get; set; } = null!;
}