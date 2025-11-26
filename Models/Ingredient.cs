using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace ProiectMediiRestaurant.Models;

[Index(nameof(Name), IsUnique = true)]
public class Ingredient
{
    public int ID { get; set; }

    [Required]
    [Display(Name = "Ingredient name")]
    [Column(TypeName = "TEXT COLLATE NOCASE")]
    public string Name { get; set; }

    [Range(0, 10000)]
    [Display(Name = "Stock quantity")]
    public decimal Quantity { get; set; } = 0;

    [Required]
    [Display(Name = "Measuring unit")]
    public string Unit { get; set; }
    
    public int? SupplierID { get; set; }
    public Supplier? Supplier { get; set; }
    
    public ICollection<Recipe>? Recipes { get; set; }
}