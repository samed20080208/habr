using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace habr.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Username == "admin" && Password == "123")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, "AdminUser"),
                    new Claim("Role", "Admin") 
                };

                var identity = new ClaimsIdentity(claims, "HabrAuthCookie");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("HabrAuthCookie", principal);

                return RedirectToPage("/Index");
            }

            ModelState.AddModelError("", "?stifad?çi ad? v? ya ?ifr? s?hvdir!");
            return Page();
        }
    }
}