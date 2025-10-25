using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MiniBlogApp.Models;
using System.Threading.Tasks;

namespace MiniBlogApp.Pages.Posts
{
    public class DeleteModel : PageModel
    {
        private readonly BlogContext _context;

        public DeleteModel(BlogContext context)
        {
            _context = context;
        }

        [BindProperty]
        public BlogPost BlogPost { get; set; } = new BlogPost();

        // GET: /Posts/Delete/3
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post == null)
                return RedirectToPage("/Posts/Index");

            BlogPost = post;
            return Page();
        }

        // POST: /Posts/Delete
        public async Task<IActionResult> OnPostAsync()
        {
            var post = await _context.BlogPosts.FindAsync(BlogPost.Id);
            if (post != null)
            {
                _context.BlogPosts.Remove(post);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Posts/Index");
        }
    }
}
