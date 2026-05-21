using System.Text;

class Teacher : Person
{
    public Teacher(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string subject)
        : base(fullName, dateOfBirth, personalEmail, notes)
    {
        Subject = subject;
    }

    public string Subject { get; }

    public override decimal CalculateScholarship()
    {
        return 0m;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, предмет: {Subject}";
    }
}

