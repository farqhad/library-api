using System.ComponentModel.DataAnnotations;

namespace Library.Api.Dtos;

public class BookInputDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Range(1450, 2100)]
    public int PublishedYear { get; set; }

    [Range(1, 10000)]
    public int PageCount { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; }

    public int AuthorId { get; set; }

    public int CategoryId { get; set; }
}