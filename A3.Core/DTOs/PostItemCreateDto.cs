using System.ComponentModel.DataAnnotations;
using A3.Core.Models;

namespace A3.Core.DTOs;

public class PostItemCreateDto
{

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Blog content required")]

    public string Content { get; set; }

    public string Author { get; set; } = "admin";

    public ICollection<Comment> Comments { get; set; }
}