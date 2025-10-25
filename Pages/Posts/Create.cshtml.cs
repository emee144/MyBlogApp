using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MiniBlogApp.Models;
using System.Threading.Tasks;

namespace MiniBlogApp.Pages.Posts
{
    public class CreateModel : PageModel
    {
        private readonly BlogContext _context;

        public CreateModel(BlogContext context)
        {
            _context = context;
        }

        [BindProperty]
        public BlogPost? BlogPost { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.BlogPosts.Add(BlogPost!);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Posts/Index");
        }
    }
}
