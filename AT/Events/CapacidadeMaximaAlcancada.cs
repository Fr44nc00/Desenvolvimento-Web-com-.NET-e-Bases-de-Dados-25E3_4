namespace AT.Events
{
    public class CapacidadeMaximaAlcancada : EventArgs
    {
        public int PacoteTuristicoId { get; }
        public int CapacidadeMaxima { get; }
        public int TotalReservas { get; }

        public CapacidadeMaximaAlcancada(int pacoteTuristicoId, int capacidadeMaxima, int totalReservas)
        {
            PacoteTuristicoId = pacoteTuristicoId;
            CapacidadeMaxima = capacidadeMaxima;
            TotalReservas = totalReservas;
        }
    }
}