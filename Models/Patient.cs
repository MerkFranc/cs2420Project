namespace ERCheckIn.Models;

public class Patient
{
    public string Id;
    public string Name;
    public int Age;
    public string Symptom;
    public int Priority;
    public int CheckInTime;
    public int CheckInSequence { get; }
    public int WaitMinutes;
    public PatientStatus Status;

    public Patient(string id, string name, int age, string symptom, int checkInTime, int checkInSequence = 0)
    {
        Id = id;
        Name = name;
        Age = age;
        Symptom = symptom;
        CheckInTime = checkInTime;
        CheckInSequence = checkInSequence;

        Priority = 0;
        WaitMinutes = 0;
        Status = PatientStatus.WaitingForNurse;
    }

    public override string ToString()
    {
        return $"{Id} | {Name} | {Status.ToDisplayString()}";
    }
}
