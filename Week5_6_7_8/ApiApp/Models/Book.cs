using System.ComponentModel.DataAnnotations;

namespace ApiApp.Models;

public class Book
{
    [Required]
    public int Id { get; set; }
    [Length(2, 25)]
    public string? Title { get; set; }
    [Range(1, 100)]
    public decimal Price { get; set; }

    // Seed data
    private static readonly List<Book> _bookList =
    [
        new Book { Id = 1, Title = "İnce Memed", Price = 20.00M },
        new Book { Id = 2, Title = "Kuyucaklı Yusuf", Price = 15.50M },
        new Book { Id = 3, Title = "Çalıkuşu", Price = 18.75M }
    ];

    public static List<Book> List => _bookList;
}