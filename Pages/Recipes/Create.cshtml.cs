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
    public class CreateModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public CreateModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Recipe Recipe { get; set; } = default!;

        [BindProperty]
        public List<IngredientSelector> IngredientList { get; set; } = new List<IngredientSelector>();

        public class IngredientSelector
        {
            public int IngredientID { get; set; }
            public string Name { get; set; }
            public bool IsSelected { get; set; }
            public decimal QuantityRequired { get; set; }
            
            public string Unit { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int? selectedMenuItemId)
        {
            var allIngredients = await _context.Ingredient.ToListAsync();
            
            IQueryable<MenuItem> menuItemsQuery = _context.MenuItem;

            if (selectedMenuItemId.HasValue)
            {
                menuItemsQuery = menuItemsQuery.Where(m => m.ID == selectedMenuItemId.Value);
                
                Recipe = new Recipe { MenuItemID = selectedMenuItemId.Value };
                
                var existingIngredientIds = await _context.Recipe
                    .Where(r => r.MenuItemID == selectedMenuItemId.Value)
                    .Select(r => r.IngredientID)
                    .ToListAsync();

                allIngredients = allIngredients
                    .Where(i => !existingIngredientIds.Contains(i.ID))
                    .ToList();
            }
            else
            {
                var productsWithRecipes = await _context.Recipe
                    .Select(r => r.MenuItemID)
                    .Distinct()
                    .ToListAsync();
                
                menuItemsQuery = menuItemsQuery.Where(m => !productsWithRecipes.Contains(m.ID));

                Recipe = new Recipe();
            }
            
            ViewData["MenuItemID"] = new SelectList(await menuItemsQuery.ToListAsync(), "ID", "Name", selectedMenuItemId);
            
            IngredientList = allIngredients.Select(i => new IngredientSelector
            {
                IngredientID = i.ID,
                Name = i.Name,
                IsSelected = false,
                QuantityRequired = 0,
                Unit = i.Unit
            }).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Recipe.MenuItemID == 0)
            {
                 ViewData["MenuItemID"] = new SelectList(_context.MenuItem, "ID", "Name");
                 return Page();
            }

            if (!IngredientList.Any(i => i.IsSelected))
            {
                ModelState.AddModelError("", "Please select at least 1 ingredient.");
                
                ViewData["MenuItemID"] = new SelectList(
                    _context.MenuItem.Where(x => x.ID == Recipe.MenuItemID), 
                    "ID", 
                    "Name", 
                    Recipe.MenuItemID);
                
                return Page();
            }
            
            foreach (var item in IngredientList)
            {
                if (item.IsSelected)
                {
                    var newRecipe = new Recipe
                    {
                        MenuItemID = Recipe.MenuItemID,
                        IngredientID = item.IngredientID,
                        QuantityRequired = item.QuantityRequired
                    };
                    _context.Recipe.Add(newRecipe);
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "There was an error on save.");
                ViewData["MenuItemID"] = new SelectList(_context.MenuItem.Where(x => x.ID == Recipe.MenuItemID), "ID", "Name", Recipe.MenuItemID);
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}