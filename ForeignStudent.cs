using System.Text;

class ForeignStudent : Student
{
    public ForeignStudent(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string recordBookNumber, double averageGrade, string status, string country, string languageLevel)
        : base(fullName, dateOfBirth, personalEmail, notes, recordBookNumber, averageGrade, status)
    {
        Country = country;
        LanguageLevel = languageLevel;
    }

    public string Country { get; }
    public string LanguageLevel { get; }

    public override decimal CalculateScholarship()
    {
        return AverageGrade >= 8.5 ? 2000m : 900m;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, країна: {Country}, мова: {LanguageLevel}";
    }
}

