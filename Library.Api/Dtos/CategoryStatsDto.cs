namespace Library.Api.Dtos;

public class CategoryStatsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BooksCount { get; set; }
}