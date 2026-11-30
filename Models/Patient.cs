namespace ERCheckIn.Models;

public class Patient
{
    public string Id;
    public string Name;
    public int Age;
    public string Symptom;
    public int Priority;
    public int CheckInTime;
    public int WaitMinutes;
    public string Status;

    public Patient(string id, string name, int age, string symptom, int checkInTime)
    {
        Id = id;
        Name = name;
        Age = age;
        Symptom = symptom;
        CheckInTime = checkInTime;

        Priority = 0;
        WaitMinutes = 0;
        Status = "Waiting for nurse";
    }
}