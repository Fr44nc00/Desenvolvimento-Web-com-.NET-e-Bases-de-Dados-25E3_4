using AT.Data;
using AT.Models;
using AT.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT.Pages.Reservas
{
    [Authorize]
    public class EditReservaModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly MulticastLogger _logger;

        public EditReservaModel(ApplicationDbContext context, MulticastLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        public Reserva Reserva { get; set; } = new();

        [BindProperty]
        public int Dias { get; set; } = 1;

        public List<Cliente> Clientes { get; set; } = new();
        public List<PacoteTuristico> Pacotes { get; set; } = new();

        public decimal? TotalCalculado { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (Id <= 0) return NotFound();

            var reservaDb = await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                    .ThenInclude(p => p.PacoteDestinos)
                        .ThenInclude(pd => pd.Destino)
                .FirstOrDefaultAsync(r => r.Id == Id);

            if (reservaDb == null) return NotFound();

            Reserva = reservaDb;

            Clientes = await _context.Clientes.AsNoTracking().ToListAsync();
            Pacotes = await _context.PacotesTuristicos
                        .AsNoTracking()
                        .Include(p => p.PacoteDestinos)
                            .ThenInclude(pd => pd.Destino)
                        .ToListAsync();

            Dias = 1;
            return Page();
        }

        public async Task<IActionResult> OnPostCalcularAsync()
        {
            await CarregarListasAsync();

            ModelState.Remove("Reserva.Cliente");
            ModelState.Remove("Reserva.PacoteTuristico");

            if (Reserva.PacoteTuristicoId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Selecione um pacote.");
                return Page();
            }

            if (Dias <= 0)
            {
                ModelState.AddModelError(string.Empty, "Informe um número de dias válido (>= 1).");
                return Page();
            }

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.PacoteDestinos)
                    .ThenInclude(pd => pd.Destino)
                .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

            if (pacote == null)
            {
                ModelState.AddModelError(string.Empty, "Pacote não encontrado.");
                return Page();
            }

            var precoEmCentavos = (int)decimal.Round(pacote.Preco * 100);
            Func<int, int, decimal> calcularTotal = (dias, precoCents) =>
            {
                var precoDecimal = precoCents / 100m;
                return dias * precoDecimal;
            };

            TotalCalculado = calcularTotal(Dias, precoEmCentavos);
            return Page();
        }

        public async Task<IActionResult> OnPostSalvarAsync()
        {
            await CarregarListasAsync();

            ModelState.Remove("Reserva.Cliente");
            ModelState.Remove("Reserva.PacoteTuristico");

            _logger.Log($"OnPostSalvar start: Id(Page)={Id}; Reserva.Id={Reserva?.Id}; ClienteId={Reserva?.ClienteId}; PacoteId={Reserva?.PacoteTuristicoId}");

            int targetId = Id != 0 ? Id : Reserva?.Id ?? 0;
            if (targetId == 0)
            {
                ModelState.AddModelError(string.Empty, "Id da reserva inválido.");
                return Page();
            }

            if (Reserva.PacoteTuristicoId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Selecione um pacote.");
            }

            if (Dias <= 0)
            {
                ModelState.AddModelError(string.Empty, "Informe um número de dias válido (>= 1).");
            }

            if (!ModelState.IsValid) return Page();

            var pacote = await _context.PacotesTuristicos
                .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

            if (pacote == null)
            {
                ModelState.AddModelError(string.Empty, "Pacote não encontrado.");
                return Page();
            }

            var totalReservas = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == pacote.Id && r.Id != targetId);
            if (totalReservas >= pacote.CapacidadeMaxima)
            {
                ModelState.AddModelError(string.Empty, "Capacidade máxima atingida para este pacote.");
                return Page();
            }

            var existing = await _context.Reservas.FirstOrDefaultAsync(r => r.Id == targetId);
            if (existing == null)
            {
                _logger.Log($"Reserva não encontrada para edição. Id={targetId}");
                return NotFound();
            }

            var precoEmCentavos = (int)decimal.Round(pacote.Preco * 100);
            Func<int, int, decimal> calcularTotal = (dias, precoCents) =>
            {
                var precoDecimal = precoCents / 100m;
                return dias * precoDecimal;
            };
            TotalCalculado = calcularTotal(Dias, precoEmCentavos);

            existing.ClienteId = Reserva.ClienteId;
            existing.PacoteTuristicoId = Reserva.PacoteTuristicoId;
            existing.DataReserva = Reserva.DataReserva;
            existing.Total = TotalCalculado ?? existing.Total;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Reservas.AnyAsync(r => r.Id == targetId)) return NotFound();
                throw;
            }

            _logger.Log($"Reserva atualizada: Id={existing.Id}; ClienteId={existing.ClienteId}; PacoteId={existing.PacoteTuristicoId}; Total={existing.Total:C}");

            return RedirectToPage("/Reservas/ReservaDetails", new { id = existing.Id });
        }

        private async Task CarregarListasAsync()
        {
            Clientes = await _context.Clientes.AsNoTracking().ToListAsync();
            Pacotes = await _context.PacotesTuristicos
                        .AsNoTracking()
                        .Include(p => p.PacoteDestinos)
                            .ThenInclude(pd => pd.Destino)
                        .ToListAsync();
        }
    }
}