using ERCheckIn.Models;
using ERCheckIn.DataStructures;
using ERCheckIn.Algorithms;
using System.Linq.Expressions;
using System.Security.AccessControl;

namespace ERCheckIn.Services;

public class ERSystem
{
    private CheckInQueue<Patient> nurseQueue = new();
    private MaxHeap doctorHeap = new();
    private HashMap<Patient> patients = new();
    private UndoStack<UndoAction> undoStack = new();
    private int currentTime = 0;
    private int nextPatientId = 101;

    // Francisco Methods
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

        Console.WriteLine($"Patient {id} checked in successfully.");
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
            {
                Console.WriteLine($"Skipped {action.ActionType} for {patient.Id} (already seen).");
                continue;
            }

            switch (action.ActionType)
            {
                case UndoActionType.CheckIn:
                    if (nurseQueue.PeekLast()?.Value != patient)
                    {
                        Console.WriteLine($"Cannot undo check-in for {patient.Id}: patient is no longer last in line.");
                        return;
                    }
                    nurseQueue.RemoveLast();
                    patients.Remove(patient.Id);
                    Console.WriteLine($"Check-in undone for {patient.Id}.");
                    return;
                case UndoActionType.AssignPriority:
                    doctorHeap.Remove(patient.Id);
                    patient.Priority = action.PreviousPriority;
                    patient.Status = PatientStatus.WaitingForNurse;
                    nurseQueue.AddToFront(patient);
                    Console.WriteLine($"Priority assignment undone for {patient.Id}.");
                    return;
            }
        }
        Console.WriteLine("No actions to undo.");
    }

    // O(n log n)
    public void DailyReport()
    {
        List<string> keys = patients.Keys();

        if (keys.Count == 0)
        {
            Console.WriteLine("No patients to report.");
            return;
        }

        Patient[] report = new Patient[keys.Count];

        // Seen patients keep their final wait. Everyone else gets their
        // wait so far, so the whole list can be sorted on one field.
        for (int i = 0; i < keys.Count; i++)
        {
            Patient patient = patients.Get(keys[i]);

            if (patient.Status != PatientStatus.Seen)
                patient.WaitMinutes = currentTime - patient.CheckInTime;

            report[i] = patient;
        }

        // Sort patients by waiting time.
        MergeSort.Sort(report);

        Console.WriteLine("\n=== Daily Report ===");

        foreach (Patient patient in report)
        {
            Console.WriteLine($"{patient.Id} | {patient.Name} | " +
            $"{patient.Status} | {patient.WaitMinutes} minutes");
        }

        // The report is sorted, so the last patient found in each
        // group has that group's longest wait.
        int seenCount = 0;
        int totalSeenWait = 0;
        Patient? longestSeen = null;
        Patient? longestWaiting = null;

        foreach (Patient patient in report)
        {
            if (patient.Status == PatientStatus.Seen)
            {
                seenCount++;
                totalSeenWait += patient.WaitMinutes;
                longestSeen = patient;
            }
            else
            {
                longestWaiting = patient;
            }
        }

        Console.WriteLine("\n=== Summary ===");
        Console.WriteLine($"Total patients: {report.Length}");
        Console.WriteLine($"Seen: {seenCount}");

        if (longestSeen != null)
        {
            double averageWait = (double)totalSeenWait / seenCount;
            Console.WriteLine($"Average wait (seen): {averageWait:F2} minutes");
            Console.WriteLine($"Longest wait (seen): {longestSeen.WaitMinutes} minutes ({longestSeen.Name})");
        }

        Console.WriteLine($"Still waiting: {report.Length - seenCount}");

        if (longestWaiting != null)
            Console.WriteLine($"Longest current wait: {longestWaiting.WaitMinutes} minutes ({longestWaiting.Name})");
    }

    // Adian Methods
    // O(log n)
    public void AssingPriority()
    {
        if (nurseQueue.GetLength() == 0)
        {
            Console.WriteLine("There are no patients waiting for the nurse.");
            return;
        }

        Console.WriteLine("Enter priority 1-5: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int priority) || priority < 1 || priority > 5)
        {
            Console.WriteLine("Invalid Priority");
            return;
        }

        Patient patient = nurseQueue.Dequeue()!.Value;

        undoStack.Push(new UndoAction(UndoActionType.AssignPriority, patient));

        patient.Priority = priority;
        patient.Status = PatientStatus.WaitingForDoctor;

        doctorHeap.Insert(patient);

        Console.WriteLine($"{patient.Name} assigned priority {priority}.");
    }

    // O(1) Average, O(n) worst case
    public void FindPatient()
    {
        Console.WriteLine("Enter patient ID: ");
        string? id = Console.ReadLine();

        if (string.IsNullOrEmpty(id))
        {
            return;
        }

        try
        {
            Patient patient = patients.Get(id.Trim().ToUpper());

            Console.WriteLine($"ID: {patient.Id}");
            Console.WriteLine($"Name: {patient.Name}");
            Console.WriteLine($"Age: {patient.Age}");
            Console.WriteLine($"Symptom: {patient.Symptom}");
            Console.WriteLine($"Priority: {patient.Priority}");
            Console.WriteLine($"Statis: {patient.Status}");

            if (patient.Status == PatientStatus.Seen)
            {
                Console.WriteLine($"Wait: {patient.WaitMinutes} minutes");
            }
            else
            {
                Console.WriteLine($"Wait: {currentTime - patient.CheckInTime} minutes");
            }
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine("Patient not found.");
        }
    }

    // O(n log n) average
    public void ShowWaiting()
    {
        Console.WriteLine("\nWaiting for Nurse: ");
        nurseQueue.PrintQueue();

        Console.WriteLine("\nWaiting for Doctor: ");

        MaxHeap tempHeap = new();

        foreach (string id in patients.Keys())
        {
            Patient patient = patients.Get(id);

            if (patient.Status == PatientStatus.WaitingForDoctor)
            {
                tempHeap.Insert(patient);
            }
        }

        while (!tempHeap.IsEmpty())
        {
            Patient patient = tempHeap.RemoveMax()!;

            Console.WriteLine($"{patient.Id} | {patient.Name} | {patient.Priority}");
        }
    } 

    // O(1)
    public void AdvanceClock()
    {
        Console.WriteLine("Enter minutes to advance: ");

        if (!int.TryParse(Console.ReadLine(), out int minutes) || minutes <= 0)
        {
            Console.WriteLine("Invalid number of minutes.");
            return;
        }

        if (minutes > int.MaxValue - currentTime)
        {
            Console.WriteLine("Time limit exceeded.");
            return;
        }

        currentTime += minutes;

        Console.WriteLine($"Current time: {currentTime} minutes");
    }
}
