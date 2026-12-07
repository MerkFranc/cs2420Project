namespace ERCheckIn.Models;

public class UndoAction
{
    public UndoActionType ActionType;
    public Patient Patient;
    public int PreviousPriority;
    public PatientStatus PreviousStatus;

    public UndoAction(UndoActionType actionType, Patient patient)
    {
        ActionType = actionType;
        Patient = patient;
        PreviousPriority = patient.Priority;
        PreviousStatus = patient.Status;
    }
}