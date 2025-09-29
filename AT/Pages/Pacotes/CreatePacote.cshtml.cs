using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Pacotes
{
    [Authorize]
    public class CreatePacoteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreatePacoteModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public PacoteTuristico Pacote { get; set; } = new();

        [BindProperty]
        public bool AplicarDesconto10 { get; set; } = true;

        [BindProperty]
        public List<int> SelectedDestinoIds { get; set; } = new();

        public List<Destino> AllDestinos { get; set; } = new();

        public async Task OnGetAsync()
        {
            AllDestinos = await _context.Destinos.OrderBy(d => d.Nome).ToListAsync();
            Pacote.DataInicio = DateTime.Today;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                AllDestinos = await _context.Destinos.OrderBy(d => d.Nome).ToListAsync();
                return Page();
            }

            if (AplicarDesconto10)
            {
                PacoteTuristico.CalculateDelegate calc = PacoteTuristico.DescontoDezPorCento;
                Pacote.AplicarDesconto(calc);
            }

            if (SelectedDestinoIds != null && SelectedDestinoIds.Any())
            {
                Pacote.PacoteDestinos = SelectedDestinoIds
                    .Select(id => new PacoteDestino { DestinoId = id })
                    .ToList();
            }

            _context.PacotesTuristicos.Add(Pacote);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Pacotes/IndexPacote");
        }
    }
}