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
        string? name = Console.ReadLine();
        if (name is null)
            return;

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Patient name is required.");
            return;
        }

        Console.WriteLine("Patient Age: ");
        string? ageInput = Console.ReadLine();
        if (ageInput is null)
            return;

        if (!int.TryParse(ageInput, out int age) || age < 0)
        {
            Console.WriteLine("Invalid age.");
            return;
        }
        
        Console.WriteLine("Patient Symptom: ");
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

        Console.WriteLine($"Patient {id} checked in succesfully");
    }

    // O(log n)
    public void CallNextPatient()
    {
        Patient? patient = doctorHeap.RemoveMax();

        if (patient == null)
        {
            Console.WriteLine("No patients waiting for doctor.");
            return;
        }

        patient.WaitMinutes = currentTime - patient.CheckInTime;
        patient.Status = PatientStatus.Seen;

        Console.WriteLine("\nCalling next patient:");
        Console.WriteLine($"ID: {patient.Id}");
        Console.WriteLine($"Name: {patient.Name}");
        Console.WriteLine($"Priority: {patient.Priority}");
        Console.WriteLine($"Symptom: {patient.Symptom}");
        Console.WriteLine($"Wait time: {patient.WaitMinutes} minutes");
    }

    public void Undo()
    {
        // Skip actions involving patients already seen
        while (!undoStack.IsEmpty())
        {
            Node<UndoAction>? node = undoStack.Pop();

            if (node == null)
                return;
            
            UndoAction action = node.Value;
            Patient patient = action.Patient;

            if (patient.Status == PatientStatus.Seen)
                continue;
            
            switch (action.ActionType)
            {
                case UndoActionType.CheckIn:
                    nurseQueue.RemoveLast();
                    patients.Remove(patient.Id);
                    Console.WriteLine($"Check-in undone for {patient.Id}.");
                    return;
                case UndoActionType.AssignPriority:
                    doctorHeap.Remove(patient.Id);
                    patient.Priority = action.PreviousPriority;
                    patient.Status = PatientStatus.WaitingForDoctor;
                    nurseQueue.AddToFront(patient);
                    Console.WriteLine($"Priority assignment undone for {patient.Id}.");
                    return;
            }
        }
        Console.WriteLine("No actions to undo.");
    }
}
