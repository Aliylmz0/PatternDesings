// See https://aka.ms/new-console-template for more information


public interface IRouteStrategy
{
    void BuildRote(string form, string to);
}

public class Car : IRouteStrategy
{
    public void BuildRote(string form, string to)
    {
        Console.WriteLine("{0} is going to {1} with Car", to, form);
    }
}

public class Walk : IRouteStrategy
{
    public void BuildRote(string form, string to)
    {
        Console.WriteLine("{0} is going to {1} with Walk", to, form);
    }
}

public class Bicycle : IRouteStrategy
{
    public void BuildRote(string form, string to)
    {
        Console.WriteLine("{0} is going to {1} with Bicycle", to, form);
    }
}

public class NavigationApp 
{
    IRouteStrategy _strategy;

    public void SetRouteStrategy(IRouteStrategy strategy)
    {
        _strategy = strategy;
    }

    public void Navigate(string form, string to)
    {
        _strategy.BuildRote(form, to);
    }
}

partial class Program
{
    static void Main(string[] args)
    {
        var app = new NavigationApp();
        app.SetRouteStrategy(new Bicycle());
        app.Navigate("kayseri","İstabul");
        var app2 = new NavigationApp();
        app2.SetRouteStrategy(new Walk());
        app2.Navigate("Home","Work");
        var app3 = new NavigationApp();
        app3.SetRouteStrategy(new Car());
        app3.Navigate("Home","FriendHome");
    }
}


//singleton,adapter,multiton





