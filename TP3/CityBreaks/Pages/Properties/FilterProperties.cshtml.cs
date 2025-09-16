using CityBreaks.Models;
using CityBreaks.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Pages.Properties
{
    public class FilterPropertiesModel : PageModel
    {
        private readonly IPropertyFilterService _filterService;

        public FilterPropertiesModel(IPropertyFilterService filterService)
        {
            _filterService = filterService;
        }

        public List<Property> Results { get; set; }

        public async Task OnGetAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName)
        {
            Results = await _filterService.GetFilteredAsync(minPrice, maxPrice, cityName, propertyName);
        }
    }
}
