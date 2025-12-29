// See https://aka.ms/new-console-template for more information

public interface IEuropeanSocket
{
    void PlugIn();
}
public class AmericanPlug
{
    public void ConnectToUSSocket()
    {
        Console.WriteLine("🔌 Amerikan fişi bağlandı (Type A)");
    }
}
public class PlugAdapter : IEuropeanSocket
{
    private readonly AmericanPlug _americanPlug;
    public PlugAdapter(AmericanPlug americanPlug)
    {
        _americanPlug = americanPlug;
    }
    public void PlugIn()
    {
        _americanPlug.ConnectToUSSocket();
    }
}
partial class Program
{
    static void Main()
    {
        AmericanPlug usPlug = new AmericanPlug();
        IEuropeanSocket adapter = new PlugAdapter(usPlug);
        adapter.PlugIn();
    }
}
