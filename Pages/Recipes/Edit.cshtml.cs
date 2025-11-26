using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProiectMediiRestaurant.Data;
using ProiectMediiRestaurant.Models;

namespace ProiectMediiRestaurant.Pages.Recipes
{
    public class EditModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public EditModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Recipe Recipe { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipe
                .Include(r => r.MenuItem)
                .Include(r => r.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (recipe == null)
            {
                return NotFound();
            }

            Recipe = recipe;
            ViewData["IngredientID"] = new SelectList(_context.Ingredient, "ID", "Name");
            ViewData["MenuItemID"] = new SelectList(_context.MenuItem, "ID", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Recipe).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecipeExists(Recipe.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Could not save change. Please try again.");
                ViewData["IngredientID"] = new SelectList(_context.Ingredient, "ID", "Name");
                ViewData["MenuItemID"] = new SelectList(_context.MenuItem, "ID", "Name");
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private bool RecipeExists(int id)
        {
            return _context.Recipe.Any(e => e.ID == id);
        }
    }
}