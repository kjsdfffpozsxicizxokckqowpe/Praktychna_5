using System.Text;

class WorkingStudent : Student
{
    public WorkingStudent(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string recordBookNumber, double averageGrade, string status, string jobTitle, int hoursPerWeek)
        : base(fullName, dateOfBirth, personalEmail, notes, recordBookNumber, averageGrade, status)
    {
        JobTitle = jobTitle;
        HoursPerWeek = Math.Clamp(hoursPerWeek, 0, 60);
    }

    public string JobTitle { get; }
    public int HoursPerWeek { get; }

    public override decimal CalculateScholarship()
    {
        return AverageGrade >= 9 ? 1200m : 0m;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, робота: {JobTitle}, годин на тиждень: {HoursPerWeek}";
    }
}

