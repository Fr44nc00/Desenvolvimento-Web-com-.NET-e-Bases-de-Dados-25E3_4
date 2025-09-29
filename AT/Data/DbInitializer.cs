using AT.Models;
using Microsoft.EntityFrameworkCore;

namespace AT.Data
{
    public class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.Migrate();

            if (context.Destinos.Any()) return;

            var d1 = new Destino { Nome = "Rio de Janeiro", Pais = "Brasil" };
            var d2 = new Destino { Nome = "Foz do Iguaçu", Pais = "Brasil" };
            var d3 = new Destino { Nome = "Lisboa", Pais = "Portugal" };

            context.Destinos.AddRange(d1, d2, d3);
            context.SaveChanges();

            var p1 = new PacoteTuristico
            {
                Titulo = "Praias do RJ",
                DataInicio = DateTime.Today.AddDays(30),
                CapacidadeMaxima = 20,
                Preco = 1299.90M
            };

            var p2 = new PacoteTuristico
            {
                Titulo = "Cataratas e Natureza",
                DataInicio = DateTime.Today.AddDays(45),
                CapacidadeMaxima = 15,
                Preco = 999.50M
            };

            context.PacotesTuristicos.AddRange(p1, p2);
            context.SaveChanges();

            var pd1 = new PacoteDestino { PacoteTuristicoId = p1.Id, DestinoId = d1.Id };
            var pd2 = new PacoteDestino { PacoteTuristicoId = p2.Id, DestinoId = d2.Id };

            context.AddRange(pd1, pd2);

            var c1 = new Cliente { Nome = "João Silva", Email = "joao@gmail.com", Endereco = new Endereco() };
            context.Clientes.Add(c1);

            context.SaveChanges();
        }
    }
}