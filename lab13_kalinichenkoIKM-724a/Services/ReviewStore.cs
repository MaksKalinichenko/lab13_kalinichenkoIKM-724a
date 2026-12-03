using lab13_kalinichenkoIKM_724a.Models;

namespace lab13_kalinichenkoIKM_724a.Services;

public class ReviewStore
{
    private readonly List<Review> _reviews = new()
    {
        new Review { Id = 1, ProductId = 1, Rating = 5, Comment = "Чудовий продукт!", DateCreated = new DateTime(2024, 10, 1) },
        new Review { Id = 2, ProductId = 1, Rating = 4, Comment = "Добре, але дорого.", DateCreated = new DateTime(2024, 10, 5) },
        new Review { Id = 3, ProductId = 2, Rating = 3, Comment = "Нормально.", DateCreated = new DateTime(2024, 11, 2) }
    };
    private int _nextId = 4;
    private readonly object _lock = new();

    public List<Review> GetByProduct(int productId)
    {
        lock (_lock) return _reviews.Where(r => r.ProductId == productId).ToList();
    }

    public Review? GetById(int id)
    {
        lock (_lock) return _reviews.FirstOrDefault(r => r.Id == id);
    }

    public Review Add(Review review)
    {
        lock (_lock)
        {
            review.Id = _nextId++;
            _reviews.Add(review);
            return review;
        }
    }

    public bool Update(int id, Review updated)
    {
        lock (_lock)
        {
            var existing = _reviews.FirstOrDefault(r => r.Id == id);
            if (existing is null) return false;
            existing.ProductId = updated.ProductId;
            existing.Rating = updated.Rating;
            existing.Comment = updated.Comment;
            existing.DateCreated = updated.DateCreated;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var existing = _reviews.FirstOrDefault(r => r.Id == id);
            return existing is not null && _reviews.Remove(existing);
        }
    }
}