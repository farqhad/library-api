namespace Library.Api.Dtos;

public class AuthorDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Country { get; set; } = string.Empty;
    public int BooksCount { get; set; }
}