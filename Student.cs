using System.Text;

class Student : Person
{
    public Student(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string recordBookNumber, double averageGrade, string status)
        : base(fullName, dateOfBirth, personalEmail, notes)
    {
        RecordBookNumber = recordBookNumber;
        AverageGrade = Math.Clamp(Math.Round(averageGrade, 2), 0, 10);
        Status = status;
        GradeJournal = [];
    }

    public string RecordBookNumber { get; }
    public double AverageGrade { get; protected set; }
    public string Status { get; protected set; }
    public Dictionary<string, double> GradeJournal { get; }

    public override decimal CalculateScholarship()
    {
        return AverageGrade >= 8 ? 1600m : 0m;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, залікова: {RecordBookNumber}, бал: {AverageGrade:F2}, статус: {Status}, стипендія: {CalculateScholarship():F2}";
    }
}

