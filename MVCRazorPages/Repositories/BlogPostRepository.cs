using MVCRazorPages.Data;
using MVCRazorPages.Model.Domain;
using Microsoft.EntityFrameworkCore;    

namespace MVCRazorPages.Repositories
{
    public class BlogPostRepository : IBlogPostRepository
    {
        private readonly RazorDbContext _razorDbContext;

        public BlogPostRepository(RazorDbContext razorDbContext)
        {
            _razorDbContext = razorDbContext;
        }

        public async Task<BlogPost> AddAsync(BlogPost blogPost)
        {
            await _razorDbContext.BlogPosts.AddAsync(blogPost);
            await _razorDbContext.SaveChangesAsync();
            return blogPost;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existingBlogPost = await _razorDbContext.BlogPosts.FindAsync(id);

            if (existingBlogPost != null)
            {
                _razorDbContext.BlogPosts.Remove(existingBlogPost);
                await _razorDbContext.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<IEnumerable<BlogPost>> GetAllAsync()
        {
            return await _razorDbContext.BlogPosts.ToListAsync();
        }

        public async Task<BlogPost> GetByIdAsync(Guid id)
        {
            return await _razorDbContext.BlogPosts.FindAsync(id);
        }

        public async Task<BlogPost> UpdateAsync(BlogPost blogPost)
        {
            var existingBlogPost = await _razorDbContext.BlogPosts.FindAsync(blogPost.Id);

            if (existingBlogPost != null)
            {
                existingBlogPost.Heading = blogPost.Heading;
                existingBlogPost.PageTitle = blogPost.PageTitle;
                existingBlogPost.Content = blogPost.Content;
                existingBlogPost.ShortDescription = blogPost.ShortDescription;
                existingBlogPost.FeatureImageUrl = blogPost.FeatureImageUrl;
                existingBlogPost.UrlHandle = blogPost.UrlHandle;
                existingBlogPost.PublishedDate = blogPost.PublishedDate;
                existingBlogPost.Author = blogPost.Author;
                existingBlogPost.Visible = blogPost.Visible;
            }

            await _razorDbContext.SaveChangesAsync();
            return existingBlogPost;
        }
    }
}
