using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using A3.Core.DTOs;
using A3.Core.Interfaces;
using A3.Core.Models;
namespace A3.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PostsController : ControllerBase
{
    private readonly IPostRepository _repository;
    public PostsController(IPostRepository repository)
    {
        _repository = repository;
    }
    // GET: api/posts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Post>>> GetAllPosts()
    {
        var posts = await _repository.GetAllAsync();
        return Ok(posts);
    }

    // GET: api/posts/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Post>> GetPost(int id)
    {
        var post = await _repository.GetByIdAsync(id);
        if (post == null)
        {
            return NotFound(new { message = $"Post with ID {id} not found" });
        }
        return Ok(post);
    }

    // Get: api/posts/postId/comments
    [HttpGet("{postId}/comments")]
    public async Task<ActionResult<IEnumerable<Comment>>> GetCommentsForPost(int postId)
    {
        // Check that the post exists first
        var postExists = await _repository.ExistsAsync(postId);
        if (!postExists)
        {
            return NotFound(new { message = $"Post with ID {postId} not found" });
        }

            // Fetch comments related to this post
            var post = await _repository.GetByIdAsync(postId);
            var comments = post.Comments;

        return Ok(comments);
    }



    // POST: api/posts
    [HttpPost]
    public async Task<ActionResult<Post>> CreatePost([FromBody] PostItemCreateDto postDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var post = new Post
        {
            Title = postDto.Title,
            Content = postDto.Content,
            Author = postDto.Author,
            // Comments = postDto.Comments
        };
        var createdPost = await _repository.CreateAsync(post);
        return CreatedAtAction(
        nameof(GetPost),
        new { id = createdPost.Id },
        createdPost
        );
    }

    // POST: api/posts/{postId}/comments
    [HttpPost("{postId}/comments")]
public async Task<ActionResult<Comment>> AddCommentToPost( int postId, [FromBody] CommentItemCreateDto commentDto, [FromServices] ICommentRepository commentRepository)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    // Validate post existence
    var post = await _repository.GetByIdAsync(postId);
    if (post == null)
        return NotFound(new { message = $"Post with ID {postId} not found" });

    // Map DTO -> Comment model
    var comment = new Comment
    {
        PostId = postId,
        Name = commentDto.Name,
        Email = commentDto.Email,
        Content = commentDto.Content,
        CreatedAt = DateTime.UtcNow
    };

    var createdComment = await commentRepository.CreateAsync(comment);

    return CreatedAtAction(
        nameof(CommentsController.GetCommentById),
        "Comments",
        new { id = createdComment.Id },
        createdComment
    );
}


    // PUT: api/tasks/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePost(int id, [FromBody] PostItemUpdateDto
    postDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            return NotFound(new { message = $"Post with ID {id} not found" });
        }
        var post = new Post
        {
            Id = id,
            Title = postDto.Title,
            Content = postDto.Content,
            Author = postDto.Author
            // Comments = postDto.Comments
        };
        var updatedPost = await _repository.UpdateAsync(post);
        return Ok(updatedPost);
    }
    // PATCH: api/posts/{id}
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchPost(int id, [FromBody]
JsonPatchDocument<Post> patchDoc)
    {
        if (patchDoc == null)
        {
            return BadRequest(new { message = "Patch document is null" });
        }
        var post = await _repository.GetByIdAsync(id);
        if (post == null)
        {
            return NotFound(new { message = $"Post with ID {id} not found" });
        }
        patchDoc.ApplyTo(post, ModelState);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        post.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(post);
        return Ok(post);
    }

    // DELETE: api/posts/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Post with ID {id} not found" });
        }
        return NoContent();
    }
}
