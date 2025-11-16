using System.ComponentModel.DataAnnotations;
using A3.Core.Models;

namespace A3.Core.DTOs;

public class CommentItemCreateDto
{

    [Required(ErrorMessage = "PostId is required")]
    public int PostId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 200 characters")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 150 characters")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Content is required")]
    [StringLength(100, ErrorMessage = "Content cannot exceed 1000 characters")]
    public string Content { get; set; }

    public Post Post { get; set; }
}