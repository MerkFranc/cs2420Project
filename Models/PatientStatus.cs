namespace ERCheckIn.Models;

// Where the patient is in the ER flow
public enum PatientStatus
{
    WaitingForNurse,   // in the nurse queue, no priority yet
    WaitingForDoctor,  // priority assigned, in the max heap
    Seen               // removed from the heap by "Call next patient"
}

public static class PatientStatusExtensions
{
    // Readable text for menus and reports
    public static string ToDisplayString(this PatientStatus status) => status switch
    {
        PatientStatus.WaitingForNurse  => "Waiting for nurse",
        PatientStatus.WaitingForDoctor => "Waiting for doctor",
        PatientStatus.Seen             => "Seen",
        _ => status.ToString()
    };
}
