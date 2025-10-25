using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MiniBlogApp.Models;
using System.Threading.Tasks;

namespace MiniBlogApp.Pages.Posts
{
    // Add the route template here
    [BindProperties]
    public class DetailsModel : PageModel
    {
        private readonly BlogContext _context;

        public DetailsModel(BlogContext context)
        {
            _context = context;
        }

        public BlogPost? BlogPost { get; set; }

        // Use id from the route
        public async Task<IActionResult> OnGetAsync(int id)
        {
            BlogPost = await _context.BlogPosts.FindAsync(id);

            if (BlogPost == null)
                return RedirectToPage("/Posts/Index");

            return Page();
        }
    }
}
