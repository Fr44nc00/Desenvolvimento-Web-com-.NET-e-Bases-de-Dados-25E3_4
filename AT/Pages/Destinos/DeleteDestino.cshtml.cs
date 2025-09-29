using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AT.Pages.Destinos
{
    [Authorize]
    public class DeleteDestinoModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteDestinoModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public Destino? Destino { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            Destino = await _context.Destinos
                .AsNoTracking()
                .Include(d => d.PacoteDestinos)
                .FirstOrDefaultAsync(d => d.Id == Id);

            if (Destino == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id <= 0) return NotFound();

            var destino = await _context.Destinos
                .Include(d => d.PacoteDestinos)
                .FirstOrDefaultAsync(d => d.Id == Id);

            if (destino == null) return NotFound();

            if (destino.PacoteDestinos != null && destino.PacoteDestinos.Count > 0)
            {
                ErrorMessage = "Não é possível excluir este destino enquanto houver pacotes associados. Remova primeiro as associações.";
                return RedirectToPage("/Destinos/DestinoDetails", new { id = Id });
            }

            _context.Destinos.Remove(destino);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Destinos/IndexDestino");
        }
    }
}