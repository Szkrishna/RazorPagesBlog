using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MVCRazorPages.Data;
using MVCRazorPages.Model.Domain;

namespace MVCRazorPages.Pages.Admin.Blogs
{
    public class EditModel : PageModel
    {
        private readonly RazorDbContext _razorDbContext;

        [BindProperty]
        public BlogPost BlogPost { get; set; }

        public EditModel(RazorDbContext razorDbContext)
        {
            _razorDbContext = razorDbContext;
        }

        public async Task OnGetAsync(Guid id)
        {
            BlogPost = await _razorDbContext.BlogPosts.FindAsync(id);
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            var existingBlogPost = await _razorDbContext.BlogPosts.FindAsync(BlogPost.Id);

            if (existingBlogPost != null)
            {
                existingBlogPost.Heading = BlogPost.Heading;
                existingBlogPost.PageTitle = BlogPost.PageTitle;
                existingBlogPost.Content = BlogPost.Content;
                existingBlogPost.ShortDescription = BlogPost.ShortDescription;
                existingBlogPost.FeatureImageUrl = BlogPost.FeatureImageUrl;
                existingBlogPost.UrlHandle = BlogPost.UrlHandle;
                existingBlogPost.PublishedDate = BlogPost.PublishedDate;
                existingBlogPost.Author = BlogPost.Author;
                existingBlogPost.Visible = BlogPost.Visible;
            }

            await _razorDbContext.SaveChangesAsync();
            return RedirectToPage("/Admin/Blogs/List");
        }
    
        public async Task<IActionResult> OnPostDeleteAsync()
        {
            var existingBlogPost = await _razorDbContext.BlogPosts.FindAsync(BlogPost.Id);

            if (existingBlogPost != null)
            {
                _razorDbContext.BlogPosts.Remove(existingBlogPost);
                await _razorDbContext.SaveChangesAsync();
            }

            return RedirectToPage("/Admin/Blogs/List");
        }
    }
}
