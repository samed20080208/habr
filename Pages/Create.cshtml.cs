using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using habr.Data;
using habr.Models;

namespace habr.Pages
{
    [Authorize(Policy = "AdminOnly")] 
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        public CreateModel(AppDbContext context) => _context = context;

        [BindProperty]
        public Article Article { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Articles.Add(Article);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}