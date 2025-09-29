using AT.Data;
using AT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Pacotes
{
    [Authorize]
    public class EditPacoteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditPacoteModel(ApplicationDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        public PacoteTuristico Pacote { get; set; } = new();

        [BindProperty]
        public List<int> SelectedDestinoIds { get; set; } = new();

        [BindProperty]
        public bool AplicarDesconto10 { get; set; }

        public List<Destino> AllDestinos { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            var pacote = await _context.PacotesTuristicos
                .AsNoTracking()
                .Include(p => p.PacoteDestinos)
                .FirstOrDefaultAsync(p => p.Id == Id);

            if (pacote == null) return NotFound();

            Pacote = pacote;
            SelectedDestinoIds = pacote.PacoteDestinos?.Select(pd => pd.DestinoId).ToList() ?? new List<int>();
            AllDestinos = await _context.Destinos.OrderBy(d => d.Nome).ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id != Pacote.Id) return BadRequest();

            AllDestinos = await _context.Destinos.OrderBy(d => d.Nome).ToListAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (AplicarDesconto10)
            {
                PacoteTuristico.CalculateDelegate calc = PacoteTuristico.DescontoDezPorCento;
                Pacote.AplicarDesconto(calc);
            }

            var existing = await _context.PacotesTuristicos
                .Include(p => p.PacoteDestinos)
                .FirstOrDefaultAsync(p => p.Id == Pacote.Id);

            if (existing == null) return NotFound();

            existing.Titulo = Pacote.Titulo;
            existing.DataInicio = Pacote.DataInicio;
            existing.CapacidadeMaxima = Pacote.CapacidadeMaxima;
            existing.Preco = Pacote.Preco;

            var currentPd = existing.PacoteDestinos ?? new List<PacoteDestino>();
            var toRemove = currentPd.Where(pd => !SelectedDestinoIds.Contains(pd.DestinoId)).ToList();
            if (toRemove.Any())
            {
                _context.PacoteDestinos.RemoveRange(toRemove);
            }

            var existingDestinoIds = currentPd.Select(pd => pd.DestinoId).ToHashSet();
            var toAdd = SelectedDestinoIds.Where(id => !existingDestinoIds.Contains(id))
                                         .Select(id => new PacoteDestino { PacoteTuristicoId = existing.Id, DestinoId = id })
                                         .ToList();
            if (toAdd.Any())
            {
                _context.PacoteDestinos.AddRange(toAdd);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/Pacotes/PacoteDetails", new { id = existing.Id });
        }
    }
}