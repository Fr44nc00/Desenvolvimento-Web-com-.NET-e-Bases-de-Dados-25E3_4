using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Clientes
{
    [Authorize]
    public class DeleteClienteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteClienteModel(ApplicationDbContext context) => _context = context;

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
                .FirstOrDefaultAsync(c => c.Id == Id);

            if (Cliente == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id <= 0) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.Reservas)
                .FirstOrDefaultAsync(c => c.Id == Id);

            if (cliente == null) return NotFound();

            if (cliente.Reservas != null && cliente.Reservas.Count > 0)
            {
                ErrorMessage = "Não é possível excluir um cliente que possua reservas. Exclua ou reatribua as reservas primeiro.";
                return RedirectToPage("/Clientes/ClienteDetails", new { id = Id });
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Clientes/IndexCliente");
        }
    }
}