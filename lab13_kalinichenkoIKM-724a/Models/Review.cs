namespace lab13_kalinichenkoIKM_724a.Models;

public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
}