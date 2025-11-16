using System.ComponentModel.DataAnnotations;

namespace A3.Core.Models;

public class Post
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Blog content required")]

    public string Content { get; set; }

    public string Author { get; set; } = "admin";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Comment> Comments { get; set; }
}