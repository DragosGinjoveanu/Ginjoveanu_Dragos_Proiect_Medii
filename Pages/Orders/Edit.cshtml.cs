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
    public class EditModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public EditModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Order
                .Include(o => o.MenuItem)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (order == null)
            {
                return NotFound();
            }

            Order = order;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Order.OrderQuantity < 1)
            {
                ModelState.AddModelError("Order.OrderQuantity", "Quantity must be at least 1.");
                
                Order = await _context.Order
                    .Include(o => o.MenuItem)
                    .FirstOrDefaultAsync(o => o.ID == Order.ID);
                    
                return Page();
            }

            var oldOrder = await _context.Order
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.ID == Order.ID);

            if (oldOrder == null)
            {
                return NotFound();
            }

            int quantityDifference = Order.OrderQuantity - oldOrder.OrderQuantity;

            if (quantityDifference == 0)
            {
                _context.Attach(Order).State = EntityState.Modified;
                Order.MenuItemID = oldOrder.MenuItemID;
                Order.OrderDate = oldOrder.OrderDate;
                Order.TotalPrice = oldOrder.TotalPrice; 

                try 
                { 
                    await _context.SaveChangesAsync(); 
                }
                catch (DbUpdateConcurrencyException) 
                { 
                    if (!OrderExists(Order.ID)) 
                    {
                        return NotFound(); 
                    }
                    else 
                    {
                        throw; 
                    }
                }
                
                return RedirectToPage("./Index");
            }

            var productWithRecipe = await _context.MenuItem
                .Include(m => m.Recipes)
                .ThenInclude(r => r.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == oldOrder.MenuItemID);

            if (quantityDifference > 0)
            {
                foreach (var line in productWithRecipe.Recipes)
                {
                    decimal neededExtra = line.QuantityRequired * quantityDifference;
                    if (line.Ingredient.Quantity < neededExtra)
                    {
                        ModelState.AddModelError("", 
                            $"Insufficient stock. Ingredient: {line.Ingredient.Name}. " +
                            $"Needed extra: {neededExtra} {line.Ingredient.Unit}, Available: {line.Ingredient.Quantity} {line.Ingredient.Unit}");
                        
                        Order.MenuItem = productWithRecipe; 
                        return Page();
                    }
                }
            }

            foreach (var line in productWithRecipe.Recipes)
            {
                decimal quantityToAdjust = line.QuantityRequired * quantityDifference;
                line.Ingredient.Quantity -= quantityToAdjust;
                _context.Update(line.Ingredient);
            }

            Order.TotalPrice = productWithRecipe.Price * Order.OrderQuantity;
            Order.OrderDate = oldOrder.OrderDate; 
            Order.MenuItemID = oldOrder.MenuItemID; 

            _context.Attach(Order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(Order.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool OrderExists(int id)
        {
            return _context.Order.Any(e => e.ID == id);
        }
    }
}