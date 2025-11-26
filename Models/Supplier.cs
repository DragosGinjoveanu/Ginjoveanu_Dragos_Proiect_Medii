using System.ComponentModel.DataAnnotations;

namespace ProiectMediiRestaurant.Models;

public class Supplier
{
    public int ID { get; set; }

    [Required]
    [Display(Name = "Supplier name")]
    [StringLength(50)]
    public string SupplierName { get; set; }

    [Display(Name = "Phone number")]
    [RegularExpression(@"^(\+40|0)7\d{8}$", ErrorMessage = "Invalid Phone number. Use one of the following formats: 07xxxxxxxx or +407xxxxxxxx.")]
    public string? PhoneNumber { get; set; }
    
    [Display(Name = "Address")]
    [StringLength(100, ErrorMessage = "The Address should be max. 100 characters long.")]
    public string? Address { get; set; }
    
    public ICollection<Ingredient>? Ingredients { get; set; }
}