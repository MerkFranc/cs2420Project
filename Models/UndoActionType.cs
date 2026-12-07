namespace ERCheckIn.Models;

// One value for each action that can be undone
public enum UndoActionType
{
    CheckIn,         // undo: remove from the nurse queue and the hash map
    AssignPriority,  // undo: remove from the heap, put back at the front of the nurse queue
    CallNext         // undo: put back in the heap with the same priority
}
