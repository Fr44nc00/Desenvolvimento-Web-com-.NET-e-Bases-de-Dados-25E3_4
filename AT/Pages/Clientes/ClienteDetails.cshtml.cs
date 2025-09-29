using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Clientes
{
    public class ClienteDetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public ClienteDetailsModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public Cliente? Cliente { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            Cliente = await _context.Clientes
                .AsNoTracking()
                .Include(c => c.Reservas)
                    .ThenInclude(r => r.PacoteTuristico)
                .FirstOrDefaultAsync(c => c.Id == Id);

            if (Cliente == null) return NotFound();

            return Page();
        }
    }
}