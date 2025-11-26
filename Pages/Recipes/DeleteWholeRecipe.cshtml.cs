using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectMediiRestaurant.Data;
using ProiectMediiRestaurant.Models;

namespace ProiectMediiRestaurant.Pages.Recipes
{
    public class DeleteWholeRecipeModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public DeleteWholeRecipeModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MenuItem MenuItem { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? menuItemId)
        {
            if (menuItemId == null)
            {
                return NotFound();
            }

            var menuitem = await _context.MenuItem.FirstOrDefaultAsync(m => m.ID == menuItemId);

            if (menuitem == null)
            {
                return NotFound();
            }
            MenuItem = menuitem;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? menuItemId)
        {
            if (menuItemId == null)
            {
                return NotFound();
            }

            var recipesToDelete = await _context.Recipe
                .Where(r => r.MenuItemID == menuItemId)
                .ToListAsync();

            if (recipesToDelete != null && recipesToDelete.Any())
            {
                _context.Recipe.RemoveRange(recipesToDelete);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}