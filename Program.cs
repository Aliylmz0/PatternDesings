
//Bir nesnenin davranışını(özeliğini) çalışma anında o sınıf değiştirmeden ve miras almadan genişletmemizi sağlar.


public interface ICoffee //her kahvenin maliyeti ve bir açıklaması olur
{
    string GetDescription();
    decimal GetCost();
}

public class PlainCoffee : ICoffee  //sade kahve
{
    public string GetDescription()
    {
        return "Sade Kahve";
    }

    public decimal GetCost()
    {
        return 20;
    }
}

public abstract class CoffeeDecorator : ICoffee
{
    protected ICoffee _coffee;

    protected CoffeeDecorator(ICoffee coffee)
    {
        _coffee = coffee;
    }

    public virtual string GetDescription()
    {
        return _coffee.GetDescription();
    }

    public virtual decimal GetCost()
    {
        return _coffee.GetCost();
    }
}
public class MilkDecorator : CoffeeDecorator
{
    public MilkDecorator(ICoffee coffee) : base(coffee) { }

    public override string GetDescription()
    {
        return base.GetDescription() + " + Süt";
    }

    public override decimal GetCost()
    {
        return base.GetCost() + 5;
    }
}

public class ChocolateDecorator : CoffeeDecorator
{
    public ChocolateDecorator(ICoffee coffee) : base(coffee) { }

    public override string GetDescription() // overide edecezki basedeki metodu değiştirelim ve base üzerinden çağıracaz ki  metodu kullanabilelim.
    {
        return base.GetDescription() + " + Çikolata";
    }

    public override decimal GetCost()
    {
        return base.GetCost() + 7;
    }
}

public class CaramelDecorator : CoffeeDecorator
{
    public CaramelDecorator(ICoffee coffee) : base(coffee) { }

    public override string GetDescription()
    {
        return base.GetDescription() + " + Karamel";
    }

    public override decimal GetCost()
    {
        return base.GetCost() + 6;
    }
}

partial class Program
{
    static void Main(string[] args)
    {
        //Sade Kahve
        ICoffee coffee = new PlainCoffee();

        Console.WriteLine(coffee.GetDescription());
        Console.WriteLine($"Fiyat: {coffee.GetCost()} TL");
        Console.WriteLine();

        //Süt + Çikolata
        ICoffee milkChocolateCoffee = new PlainCoffee();
        milkChocolateCoffee = new MilkDecorator(milkChocolateCoffee);
        milkChocolateCoffee = new ChocolateDecorator(milkChocolateCoffee);

        Console.WriteLine(milkChocolateCoffee.GetDescription());
        Console.WriteLine($"Fiyat: {milkChocolateCoffee.GetCost()} TL");
        Console.WriteLine();

        //Süt + Karamel + Çikolata
        ICoffee fullCoffee = new PlainCoffee();
        fullCoffee = new MilkDecorator(fullCoffee);
        fullCoffee = new CaramelDecorator(fullCoffee);
        fullCoffee = new ChocolateDecorator(fullCoffee);

        Console.WriteLine(fullCoffee.GetDescription());
        Console.WriteLine($"Fiyat: {fullCoffee.GetCost()} TL");
    }
}
