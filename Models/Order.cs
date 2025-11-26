using System.ComponentModel.DataAnnotations;

namespace ProiectMediiRestaurant.Models;

public class Order
{
    public int ID { get; set; }

    [Display(Name = "Product")]
    public int MenuItemID { get; set; }
    public MenuItem? MenuItem { get; set; }

    [Required]
    [Range(1, 1000, ErrorMessage = "Quantity must be at least 1.")]
    [Display(Name = "Quantity")]
    public int OrderQuantity { get; set; }

    [Display(Name = "Order Date")]
    public DateTime OrderDate { get; set; } = DateTime.Now; 

    [Display(Name = "Total Price")]
    public decimal TotalPrice { get; set; }
}