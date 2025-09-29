using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Destinos
{
    public class IndexDestinoModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexDestinoModel(ApplicationDbContext context) => _context = context;

        public List<Destino> Destinos { get; set; } = new();

        public async Task OnGetAsync()
        {
            Destinos = await _context.Destinos
                .AsNoTracking()
                .OrderBy(d => d.Nome)
                .ToListAsync();
        }
    }
}