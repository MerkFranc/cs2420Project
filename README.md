# CS2420 Group Project: Build a Real Program with Data Structures

## Program:

### GitHub Repo Link: https://github.com/MerkFranc/cs2420Project.git

### Topic

Hospital ER Check-In

### What it does

This program simulates how patients move through a hospital emergency room. Patients check in and wait for a nurse to assign them an urgency score from 1 to 5. The program then calls the most urgent patient to see the doctor first. Users can also look up patients, view waiting lists, undo actions, and generate a daily report.

### Main structures

Queue, max heap, hash map, stack, merge sort

## Group Members:

### Francisco:

**Data Structures**: 
- Max Heap (Patient priority)
- Undo Stack (Undo actions)
**Services**:
- CheckIn()
- CallNextPatient()
- Undo()
- Daily Report()

### Adian

**Data Structures**:
- Hash Map (Patient lookup)
- Queue (Nurse waiting line)
**Services**:
- AssignPriority()
- FindPatient()
- ShowWaiting()
- AdvanceClock()

## Project architecture
ERCheckIn/
├── Program.cs (Main menu, calls the ERSystems methods for each option)
├── Models/
│   ├── Patient.cs (Defines patient)
│   ├── PatientStatus.cs (The stages a patient can be in)
│   ├── UndoAction.cs   (Records actions taken so we can undo)
│   └── UndoActionType.cs (The kinds of actions the program records)
├── DataStructures/
│   ├── Node.cs (Node class. Used by stack and queueu)
│   ├── Queue.cs    (Nurse waiting list)
│   ├── MaxHeap.cs  (Doctor waiting list)
│   ├── HashMap.cs  (Stores patient records by ID so we can look up)
│   └── Stack.cs    (Stores undo records)
├── Algorithms/
│   └── MergeSort.cs    (Sorts patinets for the dialy report from shortest to longest wait time)
├── Services/
│   └── ERSystem.cs (Implements menu options)
└── README.md




