using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT.Data;
using AT.Models;

namespace AT.Pages.Clientes
{
    public class IndexClienteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexClienteModel(ApplicationDbContext context) => _context = context;

        public List<Cliente> Clientes { get; set; } = new();

        public string? Search { get; set; }

        public async Task OnGetAsync(string? search)
        {
            Search = search;

            var query = _context.Clientes
                .AsNoTracking()
                .Include(c => c.Reservas)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(c => EF.Functions.Like(c.Nome, $"%{Search}%"));
            }

            Clientes = await query
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }
    }
}