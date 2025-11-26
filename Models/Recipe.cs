using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ProiectMediiRestaurant.Models;

[Index(nameof(MenuItemID), nameof(IngredientID), IsUnique = true)]
public class Recipe
{
    public int ID { get; set; }

    public int MenuItemID { get; set; }
    public MenuItem? MenuItem { get; set; }

    public int IngredientID { get; set; }
    public Ingredient? Ingredient { get; set; }

    [Display(Name = "Necessary quantity")]
    public decimal QuantityRequired { get; set; } = 0;
}