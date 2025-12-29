public class Printer
{
    public static Dictionary<string,Printer> printers = new Dictionary<string, Printer>();

    public string Department;

    private Printer(string department)
    {
        Department = department;
        Console.WriteLine($"{department} için yazıcı oluşturulu.");
    }

  public  static Printer GetIntance(string department)
    {

        if (!printers.ContainsKey(department))
        {
            printers[department] = new Printer(department);
        }
        else
        {
            Console.WriteLine("Bir departmanda birden fazla yazıcı olmaz");
        }
        return  printers[department];
    }
}

partial class Program
{
    static void Main(string[] args)
    {
        var printer = Printer.GetIntance("IT");
        var printer2 = Printer.GetIntance("IT");
        var printer3 = Printer.GetIntance("Sales");
    }
}