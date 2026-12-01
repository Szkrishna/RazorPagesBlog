using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MVCRazorPages.Model.ViewModel;

namespace MVCRazorPages.Pages.Admin.Blogs
{
    public class AddModel : PageModel
    {
        [BindProperty]
        public AddBlogPost AddBlogRequest { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            
        }
    }
}
