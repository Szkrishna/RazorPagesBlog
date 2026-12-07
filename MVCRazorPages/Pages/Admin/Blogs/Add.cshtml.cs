using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MVCRazorPages.Data;
using MVCRazorPages.Model.Domain;
using MVCRazorPages.Model.ViewModel;

namespace MVCRazorPages.Pages.Admin.Blogs
{
    public class AddModel : PageModel
    {

        private readonly RazorDbContext _razorDbContext;

        [BindProperty]
        public AddBlogPost AddBlogRequest { get; set; }

        public AddModel(RazorDbContext razorDbContext)
        {
            _razorDbContext = razorDbContext;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var blogPost = new BlogPost
            {
                Heading = AddBlogRequest.Heading,
                PageTitle = AddBlogRequest.PageTitle,
                Content = AddBlogRequest.Content,
                ShortDescription = AddBlogRequest.ShortDescription,
                FeatureImageUrl = AddBlogRequest.FeatureImageUrl,
                UrlHandle = AddBlogRequest.UrlHandle,
                PublishedDate = AddBlogRequest.PublishedDate,
                Author = AddBlogRequest.Author,
                Visible = AddBlogRequest.Visible
            };

            await _razorDbContext.BlogPosts.AddAsync(blogPost);
            await _razorDbContext.SaveChangesAsync();

            return RedirectToPage("/Admin/Blogs/List");
        }
    }
}
