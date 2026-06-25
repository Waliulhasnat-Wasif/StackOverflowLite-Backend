namespace StackOverflowLite.Domain.Entities;

public class Tag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    // Navigation property: A tag can belong to many questions
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}