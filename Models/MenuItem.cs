using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProiectMediiRestaurant.Models;

[Index(nameof(Name), IsUnique = true)]
public class MenuItem
{
    public int ID { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Food preparation name")]
    [Column(TypeName = "TEXT COLLATE NOCASE")]
    public string Name { get; set; }

    [Range(1, 500)]
    [Column(TypeName = "decimal(6, 2)")]
    public decimal Price { get; set; } = 0;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    public ICollection<Recipe>? Recipes { get; set; }
}