using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MiniBlogApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MiniBlogApp.Pages.Posts
{
    // Optional: helps bind BlogPost automatically on POST
    [BindProperties]
    public class EditModel : PageModel
    {
        private readonly BlogContext _context;

        public EditModel(BlogContext context)
        {
            _context = context;
        }

        // Make nullable to avoid null reference warnings
        [BindProperty]
        public BlogPost? BlogPost { get; set; }

        // GET: /Posts/Edit/{id}
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return RedirectToPage("/Posts/Index");

            // Fetch post; could be null
            BlogPost = await _context.BlogPosts.FindAsync(id.Value);

            if (BlogPost == null)
                return RedirectToPage("/Posts/Index"); // post not found

            return Page();
        }

        // POST: /Posts/Edit/{id}
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || BlogPost == null)
                return Page();

            // Attach and mark as modified
            _context.Attach(BlogPost).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("/Posts/Index");
        }
    }
}
