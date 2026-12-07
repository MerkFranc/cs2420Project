using ERCheckIn.Models;
using ERCheckIn.DataStructures;

namespace ERCheckIn.Services;

public class ERSystem
{
    private CheckInQueue<Patient> nurseQueue = new();
    private MaxHeap doctorHeap = new();
    private HashMap<Patient> patients = new();
    private UndoStack<UndoAction> undoStack = new();

    private int currentTime = 0;
    private int nextPatientId = 101;

    public void CheckIn()
    {
        Console.WriteLine("Patient Name: ");
        string name = Console.ReadLine() ?? "";

        Console.WriteLine("Patient Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age) || age < 0)
        {
            Console.WriteLine("Invalid age.");
            return;
        }
        
        Console.WriteLine("Patient Symptom: ");
        string symptom = Console.ReadLine() ?? "";

        string id = $"P{nextPatientId}";

        Patient patient = new Patient(id, name, age, symptom, currentTime);

        nurseQueue.Enqueue(patient);
        patients.Set(id, patient);
        undoStack.Push(new UndoAction(UndoActionType.CheckIn, patient));

        nextPatientId++;

        Console.WriteLine($"Patient {id} checked in succesfully");
    }

}