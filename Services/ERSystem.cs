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
        Console.Write("Patient name: ");
        string? name = Console.ReadLine();
        if (name is null)
            return;

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Patient name is required.");
            return;
        }

        Console.Write("Patient age: ");
        string? ageInput = Console.ReadLine();
        if (ageInput is null)
            return;

        if (!int.TryParse(ageInput, out int age) || age < 0)
        {
            Console.WriteLine("Invalid age.");
            return;
        }
        
        Console.Write("Patient symptom: ");
        string? symptom = Console.ReadLine();
        if (symptom is null)
            return;

        if (string.IsNullOrWhiteSpace(symptom))
        {
            Console.WriteLine("Patient symptom is required.");
            return;
        }

        string id = $"P{nextPatientId}";

        Patient patient = new Patient(id, name, age, symptom, currentTime, nextPatientId);

        nurseQueue.Enqueue(patient);
        patients.Set(id, patient);
        undoStack.Push(new UndoAction(UndoActionType.CheckIn, patient));

        nextPatientId++;

        Console.WriteLine($"Patient {id} checked in successfully.");
    }

    // Removes the most urgent patient from the doctor heap and marks them seen
    // O(log n)
    public void CallNextPatient()
    {
        Patient? patient = doctorHeap.Peek();
        if (patient is null)
        {
            Console.WriteLine("No patients are waiting for a doctor.");
            return;
        }

        // Save the undo step before changing anything, so it records the old status
        undoStack.Push(new UndoAction(UndoActionType.CallNext, patient));

        doctorHeap.RemoveMax();
        patient.Status = PatientStatus.Seen;
        patient.WaitMinutes = currentTime - patient.CheckInTime;

        Console.WriteLine($"Now seeing {patient.Id}: {patient.Name}, age {patient.Age}");
        Console.WriteLine($" Priority: {patient.Priority}  Symptom: {patient.Symptom}");
        Console.WriteLine($" Waited: {patient.WaitMinutes} min");
    }

    // Pops the last action and reverses it
    // Pop is O(1); reversing is O(n) for CheckIn (RemoveLast) and AssignPriority (heap Remove), O(log n) for CallNext
    public void Undo()
    {
        Node<UndoAction>? node = undoStack.Pop();
        if (node is null)
        {
            Console.WriteLine("Nothing to undo.");
            return;
        }

        UndoAction action = node.Value;
        Patient patient = action.Patient;

        switch (action.ActionType)
        {
            case UndoActionType.CheckIn:
                nurseQueue.RemoveLast();
                patients.Remove(patient.Id);
                break;

            case UndoActionType.AssignPriority:
                doctorHeap.Remove(patient.Id);
                nurseQueue.AddToFront(patient);
                break;

            case UndoActionType.CallNext:
                doctorHeap.Insert(patient);
                break;
        }

        patient.Priority = action.PreviousPriority;
        patient.Status = action.PreviousStatus;

        Console.WriteLine($"Undid {action.ActionType} for {patient.Id}.");
    }

}
