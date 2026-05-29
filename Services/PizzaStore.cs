using PizzaCreatorV2.Models;

namespace PizzaCreatorV2.Services;

public class PizzaStore
{
    private readonly List<Pizza> _pizzas = [];
    private int _nextId = 1;

    public IReadOnlyList<Pizza> GetAll()
    {
        return _pizzas;
    }

    public void Add(string name, List<string> ingredients, decimal totalPrice) // totalPrice is sent in when a new pizza is saved.
    {
        _pizzas.Add(new Pizza
        {
            Id = _nextId++,
            Name = name,
            Ingredients = ingredients,
            TotalPrice = totalPrice // Saves the calculated total price on the pizza object.
        });
    }
}
