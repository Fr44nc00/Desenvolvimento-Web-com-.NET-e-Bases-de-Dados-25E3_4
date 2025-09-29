using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Clientes
{
    [Authorize]
    public class EditClienteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditClienteModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        public Cliente Cliente { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.Endereco)
                .FirstOrDefaultAsync(c => c.Id == Id);

            if (cliente == null) return NotFound();

            Cliente = cliente;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id != Cliente.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existing = await _context.Clientes
                .Include(c => c.Endereco)
                .FirstOrDefaultAsync(c => c.Id == Cliente.Id);

            if (existing == null) return NotFound();

            existing.Nome = Cliente.Nome;
            existing.Email = Cliente.Email;

            if (existing.Endereco == null) existing.Endereco = new Endereco();

            existing.Endereco.Logradouro = Cliente.Endereco?.Logradouro;
            existing.Endereco.Cidade = Cliente.Endereco?.Cidade;
            existing.Endereco.Estado = Cliente.Endereco?.Estado;
            existing.Endereco.Cep = Cliente.Endereco?.Cep;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Clientes.AnyAsync(c => c.Id == Cliente.Id)) return NotFound();
                throw;
            }

            return RedirectToPage("/Clientes/ClienteDetails", new { id = Cliente.Id });
        }
    }
}