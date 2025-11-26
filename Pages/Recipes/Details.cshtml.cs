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
    public class DetailsModel : PageModel
    {
        private readonly ProiectMediiRestaurant.Data.ProiectMediiRestaurantContext _context;

        public DetailsModel(ProiectMediiRestaurant.Data.ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        public Recipe Recipe { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipe.FirstOrDefaultAsync(m => m.ID == id);

            if (recipe is not null)
            {
                Recipe = recipe;

                return Page();
            }

            return NotFound();
        }
    }
}
