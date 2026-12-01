using Microsoft.EntityFrameworkCore;
using MVCRazorPages.Model.Domain;

namespace MVCRazorPages.Data
{
    public class RazorDbContext: DbContext
    {
        public RazorDbContext(DbContextOptions options): base(options)
        {
            
        }

        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Tag> Tags { get; set; }
    }
}
