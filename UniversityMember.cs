using System.Text;

abstract class UniversityMember
{
    protected UniversityMember(string fullName, DateTime dateOfBirth, string personalEmail, string notes)
    {
        FullName = string.IsNullOrWhiteSpace(fullName) ? "Невідомий учасник" : fullName.Trim();
        DateOfBirth = dateOfBirth.Date;
        PersonalEmail = personalEmail.Trim();
        Notes = notes.Trim();
    }

    public string FullName { get; protected set; }
    public DateTime DateOfBirth { get; }
    public string PersonalEmail { get; protected set; }
    public string Notes { get; protected set; }
    public bool IsEnrolled { get; private set; }

    public abstract decimal CalculateScholarship();

    public virtual void Enroll()
    {
        IsEnrolled = true;
    }

    public virtual string GetInfo()
    {
        return $"{FullName}, email: {PersonalEmail}, нотатки: {Notes}";
    }
}

