using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Pacotes
{
    public class IndexPacoteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexPacoteModel(ApplicationDbContext context) => _context = context;
        public List<PacoteTuristico> Pacotes { get; set; } = new();

        public async Task OnGetAsync()
        {
            Pacotes = await _context.PacotesTuristicos
                .AsNoTracking()
                .Include(p => p.PacoteDestinos)
                    .ThenInclude(pd => pd.Destino)
                .OrderBy(p => p.DataInicio)
                .ToListAsync();
        }
    }
}