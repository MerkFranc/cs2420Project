# CS2420 Group Project: Build a Real Program with Data Structures

**Final Submission and Presentation**: Monday, December 7
**Topic**: Hospital ER Check-In

## Main outline

1. Patient check-in
2. Nurse waiting line (Queue)
3. Assign priority (1-5)
4. Doctor waiting list (Max Heap)
5. Patient seen
6. Daily report (Merge Sort)

## Data structure outline

|   Structure   |   Purpose                 |   Big O           |
|   ---         |   ---                     |   ---             |
|   Queue       |   Nurse waiting line      |   O(1)            |
|   Max Heap    |   Patient prioritization  |   O(log n)        |
|   Hash Map    |   Patient lookup          |   O(1) average    |
|   Stack       |   Undo actions            |   O(1)*           |
|   Merge Sort  |   Daily report            |   O(n log n)      |

## Project architecture
ERCheckIn/
├── Program.cs (menu, input/output)
├── Models/
│   ├── Patient.cs
│   └── UndoAction.cs
├── DataStructures/
│   ├── Queue.cs
│   ├── MaxHeap.cs
│   ├── HashMap.cs
│   └── Stack.cs
├── Algorithms/
│   └── MergeSort.cs
├── Services/
│   └── ERSystem.cs
└── README.md

## Development outline
1. Patient class, menu, shared interfaces
2. Implement and test each structure
3. Connect structures to menu operations
4. Edge cases, undo, priority ties
5. README, testing, presentation

