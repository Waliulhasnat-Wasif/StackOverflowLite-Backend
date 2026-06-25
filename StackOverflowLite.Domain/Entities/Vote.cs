namespace StackOverflowLite.Domain.Entities;

public class Vote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;


    public Guid? QuestionId { get; set; }
    public Guid? AnswerId { get; set; }

    public bool IsUpvote { get; set; }
}