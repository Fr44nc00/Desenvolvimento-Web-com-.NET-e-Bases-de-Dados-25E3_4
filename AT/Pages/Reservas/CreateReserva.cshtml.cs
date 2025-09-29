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
    public class CreateReservaModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly MulticastLogger _logger;

        public CreateReservaModel(ApplicationDbContext context, MulticastLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        [BindProperty]
        public Reserva Reserva { get; set; } = new();

        [BindProperty]
        public int Dias { get; set; } = 1;

        public List<Cliente> Clientes { get; set; } = new();
        public List<PacoteTuristico> Pacotes { get; set; } = new();

        public decimal? TotalCalculado { get; set; }

        public async Task OnGetAsync()
        {
            Clientes = await _context.Clientes.AsNoTracking().ToListAsync();
            Pacotes = await _context.PacotesTuristicos
                        .AsNoTracking()
                        .Include(p => p.PacoteDestinos)
                            .ThenInclude(pd => pd.Destino)
                        .ToListAsync();
            Reserva.DataReserva = DateTime.Now;
        }

        public async Task<IActionResult> OnPostCalcularAsync()
        {
            await CarregarListasAsync();

            if (Reserva.PacoteTuristicoId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Selecione um pacote.");
                return Page();
            }

            if (Reserva.DataReserva == default)
            {
                Reserva.DataReserva = DateTime.Now;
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

            if (Dias <= 0)
            {
                ModelState.AddModelError(string.Empty, "Informe um número de dias válido (>= 1).");
                return Page();
            }

            TotalCalculado = Dias * pacote.Preco;
            return Page();
        }

        public async Task<IActionResult> OnPostSalvarAsync()
        {
            await CarregarListasAsync();

            if (Reserva.PacoteTuristicoId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Selecione um pacote.");
            }

            if (Reserva.ClienteId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Selecione um cliente.");
            }

            if (Dias <= 0)
            {
                ModelState.AddModelError(string.Empty, "Informe um número de dias válido (>= 1).");
            }

            if (Reserva.DataReserva == default)
            {
                Reserva.DataReserva = DateTime.Now;
            }

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.PacoteDestinos)
                    .ThenInclude(pd => pd.Destino)
                .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

            if (pacote == null)
            {
                ModelState.AddModelError(string.Empty, "Pacote não encontrado.");
            }

            var clienteExists = await _context.Clientes.AnyAsync(c => c.Id == Reserva.ClienteId);
            if (!clienteExists)
            {
                ModelState.AddModelError(string.Empty, "Cliente não encontrado.");
            }

            if (pacote != null)
            {
                TotalCalculado = Dias * pacote.Preco;
            }

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                _logger.Log($"ModelState inválido ao criar reserva: {errors}");
                return Page();
            }

            var totalReservas = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == pacote.Id && !r.IsDeleted);
            if (totalReservas >= pacote.CapacidadeMaxima)
            {
                ModelState.AddModelError(string.Empty, "Capacidade máxima atingida para este pacote.");
                return Page();
            }

            _logger.Log($"Tentativa de criar reserva: ClienteId={Reserva.ClienteId}; PacoteId={Reserva.PacoteTuristicoId}; Dias={Dias}; TotalCalculado={TotalCalculado?.ToString("F2")}");

            Reserva.Total = TotalCalculado ?? 0m;

            try
            {
                _context.Reservas.Add(Reserva);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.Log($"Erro ao salvar reserva: {ex.InnerException?.Message ?? ex.Message}");
                ModelState.AddModelError(string.Empty, "Erro ao salvar reserva no banco de dados.");
                return Page();
            }

            var totalAfterSave = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == pacote.Id && !r.IsDeleted);

            if (totalAfterSave >= pacote.CapacidadeMaxima)
            {
                Reserva.OnCapacityReached(pacote.Id, pacote.CapacidadeMaxima, totalAfterSave);
            }

            _logger.Log($"Reserva criada: Id={Reserva.Id}; ClienteId={Reserva.ClienteId}; PacoteId={Reserva.PacoteTuristicoId}; Total={Reserva.Total:C}");

            return RedirectToPage("/Reservas/IndexReserva");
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