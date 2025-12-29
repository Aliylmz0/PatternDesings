public interface ICoffee
{
    string GetCoffeName();
    int GetCoffePrice();
}

public class Espresso : ICoffee
{
    public string GetCoffeName()
    {
      return  "espresso";
    }

    public int GetCoffePrice()
    {
        return 10;
    }
}

public class TurkishCoffee : ICoffee
{
    public string GetCoffeName()=> "turkishCoffee";
    public int GetCoffePrice() => 15;
}

public static class CoffeeFactory
{
    public static ICoffee CreateCoffee(string coffeeType)
    {
        return coffeeType switch
        {
            "Espresso"   => new Espresso(),
            "Turkish"      => new TurkishCoffee(),
            _ => throw new ArgumentException("Geçersiz kahve türü")
        };
    }
}

partial class Program
{
    static void Main(string[] args)
    {
        var coffee = CoffeeFactory.CreateCoffee("Turkish");
        var coffee2 = CoffeeFactory.CreateCoffee("Espresso");

        Console.WriteLine($"{coffee.GetCoffeName()}");
        Console.WriteLine($"{coffee.GetCoffePrice()}");
        Console.WriteLine($"{coffee2.GetCoffeName()}");
        Console.WriteLine($"{coffee2.GetCoffePrice()}");
    }
}








