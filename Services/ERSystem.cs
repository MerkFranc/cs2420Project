using ERCheckIn.Models;
using ERCheckIn.DataStructures;
using ERCheckIn.Algorithms;

namespace ERCheckIn.Services;

public class ERSystem
{
    // Create nurse's queue, doctor's max heap, patient's hash map, undo stack
    private CheckInQueue<Patient> nurseQueue = new();
    private MaxHeap doctorHeap = new();
    private HashMap<Patient> patients = new();
    private UndoStack<UndoAction> undoStack = new();
     
    // Simulated clock starting at zero
    private int currentTime = 0;

    // Patinet IDs start at P101
    private int nextPatientId = 101;

    // Francisco Methods
    public void CheckIn()   // Check in a new patient
    {
        // 1. Ask for patinet's name, age, and symptom
        Console.Write("Name: ");
        string? name = Console.ReadLine();
        if (name is null)
            return;

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Patient name is required.");
            return;
        }

        Console.Write("Age: ");
        string? ageInput = Console.ReadLine();
        if (ageInput is null)
            return;

        if (!int.TryParse(ageInput, out int age) || age < 0)
        {
            Console.WriteLine("Invalid age.");
            return;
        }

        Console.Write("Symptom: ");
        string? symptom = Console.ReadLine();
        if (symptom is null)
            return;

        if (string.IsNullOrWhiteSpace(symptom))
        {
            Console.WriteLine("Patient symptom is required.");
            return;
        }

        // Assign ID
        string id = $"P{nextPatientId}";

        // Create new patient
        Patient patient = new Patient(id, name, age, symptom, currentTime, nextPatientId);

        // Add patient to the nurse's queue
        nurseQueue.Enqueue(patient);
        // Add patient to HashMap
        patients.Set(id, patient);
        // Add action to UndoStack
        undoStack.Push(new UndoAction(UndoActionType.CheckIn, patient));

        // Advance patient ID for next patient
        nextPatientId++;

        Console.WriteLine($"Patient {id} checked in successfully.");
    }

    // O(log n)
    public void CallNextPatient() // Removes the highest-priority patient from the doctor's heap. 
    {
        // Get patient form MaxHeap
        Patient? patient = doctorHeap.RemoveMax();

        // if (heap is empty) print empty message
        if (patient == null)
        {
            Console.WriteLine("No patients waiting for doctor.");
            return;
        }

        // Calculate how long patient waited
        patient.WaitMinutes = currentTime - patient.CheckInTime;
        // Mark patient as seen
        patient.Status = PatientStatus.Seen;

        // Print details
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
            // Get the top UndoAction from Stack
            UndoAction action = undoStack.Pop();

            // Get UndoAction patient info
            Patient patient = action.Patient;
            // If (patient status == seen) skip
            if (patient.Status == PatientStatus.Seen)
            {
                Console.WriteLine($"Skipped {action.ActionType} for {patient.Id} (already seen).");
                continue;
            }

            
            switch (action.ActionType)
            {   
                // If (UndoActionType == CheckIn)
                case UndoActionType.CheckIn:
                    // To undo a check-in we must remove the patient from the nurse's queu and delete their record from the hash map. 
                    if (nurseQueue.PeekLast() != patient)
                    {
                        Console.WriteLine($"Cannot undo check-in for {patient.Id}: patient is no longer last in line.");
                        return;
                    }
                    nurseQueue.RemoveLast();
                    patients.Remove(patient.Id);
                    Console.WriteLine($"Check-in undone for {patient.Id}.");
                    return;
                    // To undo a priority assignment we must remove the patient from the doctor's heap, restore their previous priority, and place them at the back of the nurse's queue. 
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
        // HashMap Key = Patient.Id, Value = Patient
        // List that holds patient's IDs
        List<string> keys = patients.Keys();

        if (keys.Count == 0)
        {
            Console.WriteLine("No patients to report.");
            return;
        }
        
        // array for report
        Patient[] report = new Patient[keys.Count];

        // fill report with patients
        for (int i = 0; i < keys.Count; i++)
        {
             // get patient details
            Patient patient = patients.Get(keys[i]);

            // Seen patients keep their final wait. Everyone else gets their wait so far, so the whole list can be sorted on one field.
            if (patient.Status != PatientStatus.Seen)
                patient.WaitMinutes = currentTime - patient.CheckInTime;

            // fill report with patients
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

        // calculate patient count, average wait for patients who where seen, and longest waits for both groups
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
                // report is sorted so longest wait should be the last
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
    public void AssignPriority()
    {
        Patient? next = nurseQueue.Peek();

        if (next == null)
        {
            Console.WriteLine("There are no patients waiting for the nurse.");
            return;
        }

        Console.WriteLine($"Next patient: {next.Id} {next.Name} ({next.Symptom})");
        Console.Write("Priority 1-5 (5 = most urgent): ");
        string? input = Console.ReadLine();

        // On bad input the patient stays at the front of the line
        if (!int.TryParse(input, out int priority) || priority < 1 || priority > 5)
        {
            Console.WriteLine("Invalid priority. Enter a number from 1 to 5.");
            return;
        }

        Patient patient = nurseQueue.Dequeue();

        undoStack.Push(new UndoAction(UndoActionType.AssignPriority, patient));

        patient.Priority = priority;
        patient.Status = PatientStatus.WaitingForDoctor;

        doctorHeap.Insert(patient);

        Console.WriteLine($"{patient.Id} is now waiting for a doctor (priority {priority}).");
    }

    // O(1) Average, O(n) worst case
    public void FindPatient()
    {
        Console.Write("Patient ID: ");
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
            Console.WriteLine($"Status: {patient.Status}");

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

    // O(n log n): copy the doctor's heap, then empty the copy in priority order
    public void ShowWaiting()
    {
        Console.WriteLine("\nWaiting for Nurse: ");
        if (nurseQueue.GetLength() == 0)
            Console.WriteLine("(none)");
        else
            nurseQueue.PrintQueue();

        Console.WriteLine("\nWaiting for Doctor: ");

        MaxHeap tempHeap = doctorHeap.Copy();

        if (tempHeap.IsEmpty())
            Console.WriteLine("(none)");

        while (!tempHeap.IsEmpty())
        {
            Patient patient = tempHeap.RemoveMax()!;

            Console.WriteLine($"{patient.Id} | {patient.Name} | {patient.Priority}");
        }
    } 

    // O(1)
    public void AdvanceClock()
    {
        Console.Write("Minutes to move forward: ");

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
