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
    public class IndexModel : PageModel
    {
        private readonly ProiectMediiRestaurantContext _context;

        public IndexModel(ProiectMediiRestaurantContext context)
        {
            _context = context;
        }

        public IList<Order> Order { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Order = await _context.Order
                .Include(o => o.MenuItem)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}