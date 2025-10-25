using Microsoft.AspNetCore.Mvc.RazorPages;
using MiniBlogApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MiniBlogApp.Pages.Posts
{
    public class IndexModel : PageModel
    {
        private readonly BlogContext _context;

        public IndexModel(BlogContext context)
        {
            _context = context;
        }

        public List<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();

        public async Task OnGetAsync()
        {
            BlogPosts = await _context.BlogPosts.ToListAsync();
        }
    }
}
