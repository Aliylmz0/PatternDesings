// See https://aka.ms/new-console-template for more information

public sealed class ElevatorController
{
    private static ElevatorController _instance;
    private static readonly object _lock = new object();
    public int CurrentFloor { get; private set; }
    private ElevatorController()
    {
        CurrentFloor = 0;
        Console.WriteLine("🛗 Asansör kontrol sistemi oluşturuldu");
    }
    
    public static ElevatorController Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new ElevatorController();
                }
                return _instance;
            }
        }
    }

    public void GoToFloor(int floor)
    {
        Console.WriteLine($"Asansör {CurrentFloor}. kattan {floor}. kata gidiyor");
        CurrentFloor = floor;
        Console.WriteLine($"Asansör şu an {CurrentFloor}. katta");
    }
}
partial class Program
{
    static void Main()
    {
        ElevatorController floor1Panel = ElevatorController.Instance;
        floor1Panel.GoToFloor(1);
        ElevatorController floor5Panel = ElevatorController.Instance;
        floor5Panel.GoToFloor(5);
        ElevatorController groundPanel = ElevatorController.Instance;
        groundPanel.GoToFloor(0);

        Console.WriteLine();
        Console.WriteLine("Aynı nesne mi?");
        Console.WriteLine(object.ReferenceEquals(floor1Panel, floor5Panel));
    }
}
