using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzaCreatorV2.Models;
using PizzaCreatorV2.Services;

namespace PizzaCreatorV2.Pages;

public class IndexModel(PizzaStore pizzaStore) : PageModel
{
    public IReadOnlyList<Pizza> Pizzas { get; private set; } = [];

    public void OnGet()
    {
        Pizzas = pizzaStore.GetAll();
    }
}
