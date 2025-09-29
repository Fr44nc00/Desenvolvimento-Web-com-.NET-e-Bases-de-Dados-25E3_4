using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Reservas
{
    public class IndexReservaModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexReservaModel(ApplicationDbContext context) => _context = context;

        public List<Reserva> Reservas { get; set; } = new();

        public async Task OnGetAsync()
        {
            Reservas = await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                .OrderByDescending(r => r.DataReserva)
                .ToListAsync();
        }
    }
}