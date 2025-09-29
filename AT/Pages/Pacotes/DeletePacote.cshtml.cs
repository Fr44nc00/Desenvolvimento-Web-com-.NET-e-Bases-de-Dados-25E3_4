using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Pacotes
{
    [Authorize]
    public class DeletePacoteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeletePacoteModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public PacoteTuristico? Pacote { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public int ReservasCount { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            Pacote = await _context.PacotesTuristicos
                .AsNoTracking()
                .Include(p => p.PacoteDestinos)
                .FirstOrDefaultAsync(p => p.Id == Id);

            if (Pacote == null) return NotFound();

            ReservasCount = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == Id);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id <= 0) return NotFound();

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.PacoteDestinos)
                .FirstOrDefaultAsync(p => p.Id == Id);

            if (pacote == null) return NotFound();

            var reservasCount = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == Id);
            if (reservasCount > 0)
            {
                ErrorMessage = "Não é possível excluir um pacote que possui reservas. Exclua ou remova as reservas primeiro.";
                return RedirectToPage("/Pacotes/PacoteDetails", new { id = Id });
            }

            if (pacote.PacoteDestinos != null && pacote.PacoteDestinos.Any())
            {
                _context.PacoteDestinos.RemoveRange(pacote.PacoteDestinos);
            }

            _context.PacotesTuristicos.Remove(pacote);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Pacotes/IndexPacote");
        }
    }
}