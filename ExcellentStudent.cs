using System.Text;

class ExcellentStudent : Student
{
    public ExcellentStudent(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string recordBookNumber, double averageGrade, string status, string achievement)
        : base(fullName, dateOfBirth, personalEmail, notes, recordBookNumber, averageGrade, status)
    {
        Achievement = achievement;
    }

    public string Achievement { get; }

    public override decimal CalculateScholarship()
    {
        return base.CalculateScholarship() + 900m;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, досягнення: {Achievement}";
    }
}

