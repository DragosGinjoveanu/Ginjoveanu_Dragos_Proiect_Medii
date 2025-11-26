using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectMediiRestaurant.Data;
using ProiectMediiRestaurant.Models;

namespace ProiectMediiRestaurant.Pages.Orders
{
    public class DeleteModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public DeleteModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Order
                .Include(o => o.MenuItem)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (order == null) return NotFound();
            
            Order = order;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Order
                .Include(o => o.MenuItem)
                .ThenInclude(m => m.Recipes)
                .ThenInclude(r => r.Ingredient)
                .FirstOrDefaultAsync(o => o.ID == id);

            if (order != null)
            {
                foreach (var line in order.MenuItem.Recipes)
                {
                    decimal amountToRestore = line.QuantityRequired * order.OrderQuantity;
                    line.Ingredient.Quantity += amountToRestore;
                    _context.Update(line.Ingredient);
                }

                _context.Order.Remove(order);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}