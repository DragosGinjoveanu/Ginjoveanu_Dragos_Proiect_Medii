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

namespace ProiectMediiRestaurant.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public CreateModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public IActionResult OnGet()
        {
            var productsWithRecipes = _context.MenuItem
                .Where(m => m.Recipes.Any())
                .ToList();

            ViewData["MenuItemID"] = new SelectList(productsWithRecipes, "ID", "Name");
            
            Order = new Order 
            { 
                OrderDate = DateTime.Now,
                OrderQuantity = 1
            };
            
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Order.MenuItemID == 0 || Order.OrderQuantity < 1)
            {
                PopulateDropdown();
                return Page();
            }

            var selectedProduct = await _context.MenuItem
                .Include(m => m.Recipes)
                .ThenInclude(r => r.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == Order.MenuItemID);

            if (selectedProduct == null) return NotFound();

            foreach (var recipeLine in selectedProduct.Recipes)
            {
                decimal quantityNeeded = recipeLine.QuantityRequired * Order.OrderQuantity;

                if (recipeLine.Ingredient.Quantity < quantityNeeded)
                {
                    ModelState.AddModelError("", 
                        $"Insufficient stock for '{recipeLine.Ingredient.Name}'. " +
                        $"Needed: {quantityNeeded} {recipeLine.Ingredient.Unit}, " +
                        $"Available: {recipeLine.Ingredient.Quantity} {recipeLine.Ingredient.Unit}.");
                    
                    PopulateDropdown();
                    return Page();
                }
            }

            foreach (var recipeLine in selectedProduct.Recipes)
            {
                decimal quantityNeeded = recipeLine.QuantityRequired * Order.OrderQuantity;
                recipeLine.Ingredient.Quantity -= quantityNeeded;
                _context.Update(recipeLine.Ingredient);
            }

            Order.OrderDate = DateTime.Now;
            Order.TotalPrice = selectedProduct.Price * Order.OrderQuantity;

            _context.Order.Add(Order);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void PopulateDropdown()
        {
             var productsWithRecipes = _context.MenuItem
                .Where(m => m.Recipes.Any())
                .ToList();
            ViewData["MenuItemID"] = new SelectList(productsWithRecipes, "ID", "Name", Order.MenuItemID);
        }
    }
}