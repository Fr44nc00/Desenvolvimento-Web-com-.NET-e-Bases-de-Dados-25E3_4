using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Reservas
{
    public class ReservaDetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public ReservaDetailsModel(ApplicationDbContext context) => _context = context;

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
                    .ThenInclude(p => p.PacoteDestinos)
                        .ThenInclude(pd => pd.Destino)
                .FirstOrDefaultAsync(r => r.Id == Id);

            if (Reserva == null) return NotFound();

            return Page();
        }
    }
}