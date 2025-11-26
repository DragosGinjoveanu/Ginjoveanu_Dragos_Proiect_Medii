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
    public class IndexModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public IndexModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        public IList<Recipe> Recipe { get;set; } = default!;
        
        public int TotalIngredientsCount { get; set; }

        public async Task OnGetAsync(int? menuItemId)
        {
            var query = _context.Recipe
                .Include(r => r.Ingredient)
                .Include(r => r.MenuItem)
                .AsQueryable();
            
            if (menuItemId.HasValue)
            {
                query = query.Where(r => r.MenuItemID == menuItemId.Value);
            }
            
            Recipe = await query.ToListAsync();
            TotalIngredientsCount = await _context.Ingredient.CountAsync();
            ViewData["CurrentFilter"] = menuItemId;
        }
    }
}