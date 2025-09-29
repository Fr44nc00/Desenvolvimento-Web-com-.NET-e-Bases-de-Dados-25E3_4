using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Destinos
{
    public class DestinoDetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DestinoDetailsModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public Destino? Destino { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            Destino = await _context.Destinos
                .AsNoTracking()
                .Include(d => d.PacoteDestinos)
                    .ThenInclude(pd => pd.PacoteTuristico)
                .FirstOrDefaultAsync(d => d.Id == Id);

            if (Destino == null) return NotFound();

            return Page();
        }
    }
}