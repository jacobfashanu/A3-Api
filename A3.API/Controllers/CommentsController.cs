using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using A3.Core.DTOs;
using A3.Core.Interfaces;
using A3.Core.Models;

namespace A3.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly ICommentRepository _repository;

    public CommentsController(ICommentRepository repository)
    {
        _repository = repository;
    }

    // GET: api/comments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Comment>>> GetAllComments()
    {
        var comments = await _repository.GetAllAsync();
        return Ok(comments);
    }

    // GET: api/comments/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Comment>> GetCommentById(int id)
    {
        var comment = await _repository.GetByIdAsync(id);
        if (comment == null)
            return NotFound(new { message = $"Comment with ID {id} not found" });

        return Ok(comment);
    }

    // Get: api/posts

    // POST: api/comments
    // [HttpPost]
    // public async Task<ActionResult<Comment>> CreateComment([FromBody] CommentItemCreateDto commentDto)
    // {
    //     if (!ModelState.IsValid)
    //         return BadRequest(ModelState);

    //     var comment = new Comment
    //     {
    //         PostId = commentDto.PostId,
    //         Name = commentDto.Name,
    //         Email = commentDto.Email,
    //         Content = commentDto.Content,
    //         Post = commentDto.Post
    //     };

    //     var createdComment = await _repository.CreateAsync(comment);

    //     return CreatedAtAction(nameof(GetCommentById), new { id = createdComment.Id }, createdComment);
    // }

    // PUT: api/comments/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<Comment>> UpdateComment(int id, [FromBody] CommentItemUpdateDto commentDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
            return NotFound(new { message = $"Comment with ID {id} not found" });

        var comment = new Comment
        {
            Id = id,
            PostId = commentDto.PostId,
            Name = commentDto.Name,
            Email = commentDto.Email,
            Content = commentDto.Content,
            Post = commentDto.Post
        };

        var updatedComment = await _repository.UpdateAsync(comment);
        return Ok(updatedComment);
    }

    // PATCH: api/comments/{id}
    [HttpPatch("{id}")]
    public async Task<ActionResult<Comment>> PatchComment(int id, [FromBody] JsonPatchDocument<Comment> patchDoc)
    {
        if (patchDoc == null)
            return BadRequest(new { message = "Patch document is null" });

        var comment = await _repository.GetByIdAsync(id);
        if (comment == null)
            return NotFound(new { message = $"Comment with ID {id} not found" });

        patchDoc.ApplyTo(comment, ModelState);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _repository.UpdateAsync(comment);
        return Ok(comment);
    }

    // DELETE: api/comments/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteComment(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Comment with ID {id} not found" });

        return NoContent();
    }
}
