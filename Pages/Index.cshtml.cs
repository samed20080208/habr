using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using habr.Data;
using habr.Models;

namespace habr.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Article> Articles { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public async Task<IActionResult> OnGetAsync(int p = 1)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Login");
            }

            int pageSize = 3;
            CurrentPage = p;

            var totalItems = await _context.Articles.CountAsync();
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            Articles = await _context.Articles
                .OrderByDescending(a => a.CreatedAt)
                .Skip((p - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Page();
        }
    }
}