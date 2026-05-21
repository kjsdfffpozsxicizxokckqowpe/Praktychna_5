using System.Text;

sealed class Professor : Teacher
{
    public Professor(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string subject, string degree)
        : base(fullName, dateOfBirth, personalEmail, notes, subject)
    {
        Degree = degree;
    }

    public string Degree { get; }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, ступінь: {Degree}";
    }
}

