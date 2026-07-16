using System.ComponentModel.DataAnnotations;

namespace Library.Api.Dtos;

public class AuthorInputDto
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public DateOnly BirthDate { get; set; }

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;
}