namespace Library.Api.Dtos;

public class PopularBookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public int LoansCount { get; set; }
}