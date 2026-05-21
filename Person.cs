using System.Text;

abstract class Person : UniversityMember
{
    protected Person(string fullName, DateTime dateOfBirth, string personalEmail, string notes)
        : base(fullName, dateOfBirth, personalEmail, notes)
    {
    }

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Year;
            return DateOfBirth > today.AddYears(-age) ? age - 1 : age;
        }
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, вік: {Age}";
    }
}

