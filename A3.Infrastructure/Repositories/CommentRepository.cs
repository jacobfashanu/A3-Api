using Microsoft.EntityFrameworkCore;
using A3.Core.Interfaces;
using A3.Core.Models;
using A3.Infrastructure.Data;
namespace A3.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

public class CommentRepository : ICommentRepository
{
    private readonly ApplicationDbContext _context;

    public CommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Comment>> GetAllAsync()
    {
        return await _context.Comments.ToListAsync();
    }
    public async Task<Comment?> GetByIdAsync(int id)
    {
        return await _context.Comments.FindAsync(id);
    }

    public async Task<IEnumerable<Comment>> GetAllByPostAsync(int postid)
    {
        var post = await _context.Posts.FindAsync(postid);
        if (post == null)
        {
            return null;
        }
        return post.Comments;
    }
    public async Task<Comment> CreateAsync(Comment comment)
    {
        comment.CreatedAt = DateTime.UtcNow;
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }
    public async Task<Comment?> UpdateAsync(Comment comment)
    {
        var existingComment = await _context.Comments.FindAsync(comment.Id);

        if (existingComment == null)
        {
            return null;
        }
        existingComment.PostId = comment.PostId;
        existingComment.Name = comment.Name;
        existingComment.Email = comment.Email;
        existingComment.Content = comment.Content;
        existingComment.Post = comment.Post;
        await _context.SaveChangesAsync();
        return existingComment;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
        {
            return false;
        }
        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Comments.AnyAsync(t => t.Id == id);
    }
}