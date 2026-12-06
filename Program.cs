using ERCheckIn.Services;

namespace ERCheckIn;
// Main menu and user input
class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        ERSystem erSystem = new ERSystem();

        while (running)
        {
            ShowMenu();
            string? choice = Console.ReadLine();
            if (choice is null)
                break;

            switch (choice)
            {
                case "1":
                    erSystem.CheckIn();
                        break;
                case "2":
                    Console.WriteLine("Assign priority");
                    break;
                case "3":
                    Console.WriteLine("Call next patient");
                    break;
                case "4":
                    Console.WriteLine("Find patient");
                    break;
                case "5":
                    Console.WriteLine("Show waiting");
                    break;
                case "6":
                    Console.WriteLine("Undo");
                    break;
                case "7":
                    Console.WriteLine("Advance clock");
                    break;
                case "8":
                    Console.WriteLine("Daily report");
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("\n=== ER Check-In ===");
        Console.WriteLine("1. Check in");
        Console.WriteLine("2. Assign priority");
        Console.WriteLine("3. Call next patient");
        Console.WriteLine("4. Find patient");
        Console.WriteLine("5. Show waiting");
        Console.WriteLine("6. Undo");
        Console.WriteLine("7. Advance clock");
        Console.WriteLine("8. Daily report");
        Console.WriteLine("0. Exit");
        Console.Write("\nSelect an option: ");
    }
}
