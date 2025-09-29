using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Destinos
{
    [Authorize]
    public class EditDestinoModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditDestinoModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        public Destino Destino { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            var destino = await _context.Destinos
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == Id);

            if (destino == null) return NotFound();

            Destino = destino;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id != Destino.Id) return BadRequest();

            if (!ModelState.IsValid) return Page();

            try
            {
                _context.Attach(Destino).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.Destinos.AnyAsync(d => d.Id == Destino.Id);
                if (!exists) return NotFound();
                throw;
            }

            return RedirectToPage("/Destinos/DestinoDetails", new { id = Destino.Id });
        }
    }
}