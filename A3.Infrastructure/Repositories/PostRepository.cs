using Microsoft.EntityFrameworkCore;
using A3.Core.Interfaces;
using A3.Core.Models;
using A3.Infrastructure.Data;
namespace A3.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

public class PostRepository : IPostRepository
{
    private readonly ApplicationDbContext _context;

    public PostRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Post>> GetAllAsync()
    {
        return await _context.Posts
            .Include(p => p.Comments)
            .ToListAsync();
    }


    public async Task<Post?> GetByIdAsync(int id)
    {
        return await _context.Posts
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);
    }


    public async Task<Post> CreateAsync(Post post)
    {
        post.CreatedAt = DateTime.UtcNow;
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
        return post;
    }
    public async Task<Post?> UpdateAsync(Post post)
    {
        var existingPost = await _context.Posts.FindAsync(post.Id);

        if (existingPost == null)
        {
            return null;
        }
        existingPost.Title = post.Title;
        existingPost.Content = post.Content;
        existingPost.Author = post.Author;
        existingPost.Comments = post.Comments;
        existingPost.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return existingPost;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        // Load the post and include its comments
        var post = await _context.Posts
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            return false;

        // Remove all comments for this post
        if (post.Comments != null && post.Comments.Any())
        {
            _context.Comments.RemoveRange(post.Comments);
        }

        // Remove the post itself
        _context.Posts.Remove(post);

        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Posts.AnyAsync(t => t.Id == id);
    }
}