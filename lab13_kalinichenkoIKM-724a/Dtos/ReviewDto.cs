using System.ComponentModel.DataAnnotations;

namespace lab13_kalinichenkoIKM_724a.Dtos;

public class ReviewDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, 5, ErrorMessage = "Рейтинг має бути від 1 до 5")]
    public int Rating { get; set; }

    [Required, StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    public DateTime DateCreated { get; set; }
}