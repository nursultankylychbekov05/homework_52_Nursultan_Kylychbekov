namespace WebApplication1.Models;

public class Review
{
    public int Id { get; set; }
    public int PhoneId { get; set; }
    public Phone? Phone { get; set; }

    public string AuthorName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int Rating { get; set; }
}