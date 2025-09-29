using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT.Pages.Clientes
{
    [Authorize]
    public class CreateClienteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateClienteModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Cliente Cliente { get; set; } = new();

        public void OnGet()
        {
            Cliente.Endereco = new Endereco();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Clientes.Add(Cliente);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Clientes/IndexCliente");
        }
    }
}