using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzaCreatorV2.Services;

namespace PizzaCreatorV2.Pages;

public class CreateModel(PizzaStore pizzaStore) : PageModel
{
    public Dictionary<string, decimal> AvailableIngredients { get; } = new() // Each ingredient name has a price connected to it.
    {
        ["Cheese"] = 12, // Cheese costs 12 kr.
        ["Tomato sauce"] = 8, // Tomato sauce costs 8 kr.
        ["Pepperoni"] = 18, // Pepperoni costs 18 kr.
        ["Mushrooms"] = 10, // Mushrooms cost 10 kr.
        ["Onion"] = 6, // Onion costs 6 kr.
        ["Ham"] = 16, // Ham costs 16 kr.
        ["Pineapple"] = 10, // Pineapple costs 10 kr.
        ["Olives"] = 9, // Olives cost 9 kr.
        ["Basil"] = 7 // Basil costs 7 kr.
    };

    [BindProperty]
    [Required]
    [Display(Name = "Pizza name")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [MinLength(1, ErrorMessage = "Choose at least one ingredient.")]
    public List<string> SelectedIngredients { get; set; } = [];

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var totalPrice = SelectedIngredients.Sum(ingredient => AvailableIngredients[ingredient]); // Adds the prices for all selected ingredients.

        pizzaStore.Add(Name, SelectedIngredients, totalPrice); // Saves the pizza together with its total price.
        return RedirectToPage("/Index");
    }
}
