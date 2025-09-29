using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Pacotes
{
    public class PacoteDetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public PacoteDetailsModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public PacoteTuristico? Pacote { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            Pacote = await _context.PacotesTuristicos
                .AsNoTracking()
                .Include(p => p.PacoteDestinos)
                    .ThenInclude(pd => pd.Destino)
                .FirstOrDefaultAsync(p => p.Id == Id);

            if (Pacote == null) return NotFound();

            return Page();
        }
    }
}