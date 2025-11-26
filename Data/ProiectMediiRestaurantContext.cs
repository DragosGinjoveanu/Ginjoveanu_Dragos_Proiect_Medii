using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProiectMediiRestaurant.Models;

namespace ProiectMediiRestaurant.Data
{
    public class ProiectMediiRestaurantContext : DbContext
    {
        public ProiectMediiRestaurantContext (DbContextOptions<ProiectMediiRestaurantContext> options)
            : base(options)
        {
        }

        public DbSet<ProiectMediiRestaurant.Models.Ingredient> Ingredient { get; set; } = default!;
        public DbSet<ProiectMediiRestaurant.Models.MenuItem> MenuItem { get; set; } = default!;
        public DbSet<ProiectMediiRestaurant.Models.Recipe> Recipe { get; set; } = default!;
        public DbSet<ProiectMediiRestaurant.Models.Supplier> Supplier { get; set; } = default!;
        public DbSet<ProiectMediiRestaurant.Models.Order> Order { get; set; } = default!;
    }
}
