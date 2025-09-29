namespace AT.Models
{
    public class PacoteDestino
    {
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public int DestinoId { get; set; }
        public Destino Destino { get; set; } = default!;
    }
}