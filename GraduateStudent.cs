using System.Text;

sealed class GraduateStudent : Student
{
    public GraduateStudent(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string recordBookNumber, double averageGrade, string status, string thesisTopic)
        : base(fullName, dateOfBirth, personalEmail, notes, recordBookNumber, averageGrade, status)
    {
        ThesisTopic = thesisTopic;
    }

    public string ThesisTopic { get; }

    public override decimal CalculateScholarship()
    {
        return AverageGrade >= 8 ? 2200m : 0m;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, тема диплома: {ThesisTopic}";
    }
}

