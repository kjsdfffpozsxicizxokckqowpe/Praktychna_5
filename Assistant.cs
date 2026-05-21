using System.Text;

class Assistant : Teacher
{
    public Assistant(string fullName, DateTime dateOfBirth, string personalEmail, string notes, string subject, int laboratoryCount)
        : base(fullName, dateOfBirth, personalEmail, notes, subject)
    {
        LaboratoryCount = laboratoryCount;
    }

    public int LaboratoryCount { get; }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, лабораторних: {LaboratoryCount}";
    }
}

