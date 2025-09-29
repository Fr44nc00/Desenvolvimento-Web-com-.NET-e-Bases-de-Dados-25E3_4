using AT.Data;
using AT.Models;
using AT.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Reservas
{
    [Authorize]
    public class DeleteReservaModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly MulticastLogger _logger;

        public DeleteReservaModel(ApplicationDbContext context, MulticastLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public Reserva? Reserva { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            Reserva = await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                .FirstOrDefaultAsync(r => r.Id == Id);

            if (Reserva == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id <= 0) return NotFound();

            var reserva = await _context.Reservas.FirstOrDefaultAsync(r => r.Id == Id);
            if (reserva == null) return NotFound();

            reserva.IsDeleted = true;
            reserva.DeletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.Log($"Reserva marcada como excluída: Id={reserva.Id}; ClienteId={reserva.ClienteId}; PacoteId={reserva.PacoteTuristicoId}; DeletedAt={reserva.DeletedAt:O}");

            return RedirectToPage("/Reservas/IndexReserva");
        }
    }
}