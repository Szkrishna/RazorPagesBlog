using MVCRazorPages.Model.Domain;

namespace MVCRazorPages.Repositories
{
    public interface IBlogPostRepository
    {
        Task <IEnumerable<BlogPost>> GetAllAsync();

        Task <BlogPost> GetByIdAsync(Guid id);

        Task <BlogPost> AddAsync(BlogPost blogPost);

        Task <BlogPost> UpdateAsync(BlogPost blogPost);

        Task<bool> DeleteAsync(Guid id);
    }
}
