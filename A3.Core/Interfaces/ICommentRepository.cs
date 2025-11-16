using A3.Core.Models;

namespace A3.Core.Interfaces;

public interface ICommentRepository
{
    Task<IEnumerable<Comment>> GetAllAsync();
    Task<Comment?> GetByIdAsync(int id);
    Task<IEnumerable<Comment>> GetAllByPostAsync(int postid);
    Task<Comment> CreateAsync(Comment comment);
    Task<Comment?> UpdateAsync(Comment comment);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
} 
