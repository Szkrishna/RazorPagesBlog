using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MVCRazorPages.Data;
using MVCRazorPages.Model.Domain;

namespace MVCRazorPages.Pages.Admin.Blogs
{
    public class ListModel : PageModel
    {
        private readonly RazorDbContext _razorDbContext;

        public List<BlogPost> BlogPosts { get; set; }

        public ListModel(RazorDbContext razorDbContext)
        {
            _razorDbContext = razorDbContext;
        }

        public async Task OnGetAsync()
        {
            BlogPosts = await _razorDbContext.BlogPosts.ToListAsync();
        }
    }
}
