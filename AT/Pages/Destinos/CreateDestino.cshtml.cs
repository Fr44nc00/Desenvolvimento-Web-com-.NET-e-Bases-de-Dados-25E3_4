using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT.Pages.Destinos
{
    [Authorize]
    public class CreateDestinoModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateDestinoModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Destino Destino { get; set; } = new();

        public void OnGet()
        {}

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Destinos.Add(Destino);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Destinos/IndexDestino");
        }
    }
}