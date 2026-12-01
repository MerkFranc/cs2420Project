namespace ERCheckIn.Models;

public class UndoAction
{
    public string ActionType;
    public Patient Patient;
    public int PreviousPriority;

    public UndoAction(string actionType, Patient patient)
    {
        ActionType = actionType;
        Patient = patient;
        PreviousPriority = patient.Priority;
    }

    
}