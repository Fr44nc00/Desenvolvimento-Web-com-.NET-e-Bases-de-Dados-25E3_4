using CityBreaks.Models;

namespace CityBreaks.Services
{
    public interface IPropertyFilterService
    {
        Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName);
    }
}
