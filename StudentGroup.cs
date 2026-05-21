using System.Text;

sealed class StudentGroup
{
    private readonly List<UniversityMember> _members = [];

    public StudentGroup(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public IReadOnlyList<UniversityMember> Members => _members;

    public void AddMember(UniversityMember member)
    {
        _members.Add(member);
    }

    public List<T> GetMembersByType<T>() where T : UniversityMember
    {
        return _members.OfType<T>().ToList();
    }

    public decimal GetTotalScholarship()
    {
        return _members.Sum(member => member.CalculateScholarship());
    }

    public string GetAllMembersInfo()
    {
        return FormatMembers(_members);
    }

    public string FormatMembers(IEnumerable<UniversityMember> members)
    {
        var builder = new StringBuilder();
        foreach (var member in members)
        {
            builder.AppendLine(member.GetInfo());
        }

        return builder.Length == 0 ? "Учасників цього типу немає." : builder.ToString();
    }

    public string GetScholarshipReport()
    {
        var builder = new StringBuilder();
        foreach (var member in _members)
        {
            builder.AppendLine($"{member.FullName}: {member.CalculateScholarship():F2}");
        }

        builder.AppendLine($"Разом: {GetTotalScholarship():F2}");
        return builder.ToString();
    }
}
