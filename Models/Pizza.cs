namespace PizzaCreatorV2.Models;

public class Pizza
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<string> Ingredients { get; set; } = [];

    public decimal TotalPrice { get; set; } // Stores the full price of this pizza after all ingredient prices are added together.
}
