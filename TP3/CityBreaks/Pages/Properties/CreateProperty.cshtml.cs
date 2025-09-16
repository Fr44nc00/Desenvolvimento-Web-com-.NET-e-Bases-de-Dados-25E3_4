using CityBreaks.Data;
using CityBreaks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Pages.Properties
{
    public class CreatePropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public CreatePropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Property Property { get; set; }

        public SelectList Cities { get; set; }

        public async Task OnGetAsync()
        {
            var cidades = await _context.Cities
                .Include(c => c.Country)
                .ToListAsync();

            Cities = new SelectList(cidades, "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            await _context.Properties.AddAsync(Property);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}