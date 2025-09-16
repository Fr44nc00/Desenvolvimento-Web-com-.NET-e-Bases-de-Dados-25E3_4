using CityBreaks.Data;
using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Services
{
    public class PropertyFilterService : IPropertyFilterService
    {
        private readonly CityBreaksContext _context;

        public PropertyFilterService(CityBreaksContext context)
        {
            _context = context;
        }

        public async Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName)
        {
            var query = _context.Properties
                .Include(p => p.City)
                .ThenInclude(c => c.Country)
                .Where(p => p.DeletedAt == null)
                .AsQueryable();

            if (minPrice.HasValue)
                query = query.Where(p => p.PricePerNight >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.PricePerNight <= maxPrice.Value);

            if (!string.IsNullOrWhiteSpace(cityName))
                query = query.Where(p => EF.Functions.Collate(p.City.Name, "NOCASE").Contains(cityName));

            if (!string.IsNullOrWhiteSpace(propertyName))
                query = query.Where(p => EF.Functions.Collate(p.Name, "NOCASE").Contains(propertyName));

            return await query.ToListAsync();
        }
    }
}
