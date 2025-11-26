using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProiectMediiRestaurant.Data;
using ProiectMediiRestaurant.Models;

namespace ProiectMediiRestaurant.Pages.Ingredients
{
    public class CreateModel : PageModel
    {
        private readonly ProiectMediiRestaurant.Data.ProiectMediiRestaurantContext _context;

        public CreateModel(ProiectMediiRestaurant.Data.ProiectMediiRestaurantContext context)
        {
            _context = context;
        }
        
        public IActionResult OnGet()
        {
            ViewData["SupplierID"] = new SelectList(_context.Supplier, "ID", "SupplierName");
            var units = new List<string> { "kg", "g", "l", "ml", "buc" };
            ViewData["UnitOptions"] = new SelectList(units);
            
            Ingredient = new Ingredient(); 
            return Page();
        }

        [BindProperty]
        public Ingredient Ingredient { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
    
            _context.Ingredient.Add(Ingredient);
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ModelState.AddModelError("Ingredient.Name", "There is already an ingredient with this name. Please choose another one.");
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
