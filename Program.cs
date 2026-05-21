using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var group = DemoData.CreateGroup();

while (true)
{
    PrintMenu(group);
    var choice = Read("Ваш вибір: ");

    switch (choice)
    {
        case "25":
            AddRegularStudent(group);
            break;
        case "26":
            AddSpecialStudent(group);
            break;
        case "27":
            Console.WriteLine(group.GetAllMembersInfo());
            break;
        case "28":
            Console.WriteLine(group.GetScholarshipReport());
            break;
        case "29":
            ShowByType(group);
            break;
        case "30":
            DemoInheritance(group);
            break;
        case "31":
            DemoTeachers(group);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Пункти 1-24 збережені як попередні можливості системи. У цій роботі активні пункти 25-31.");
            break;
    }

    Pause();
}

static void PrintMenu(StudentGroup group)
{
    Console.Clear();
    Console.WriteLine("Student Group Management System: наслідування");
    Console.WriteLine($"Група: {group.Name}, учасників: {group.Members.Count}");
    Console.WriteLine("1-24. Пункти попередніх практичних");
    Console.WriteLine("25. Додати звичайного студента");
    Console.WriteLine("26. Додати відмінника / іноземного / працюючого студента");
    Console.WriteLine("27. Вивести всіх членів університету");
    Console.WriteLine("28. Розрахувати стипендію для всіх");
    Console.WriteLine("29. Показати інформацію про конкретний тип студента");
    Console.WriteLine("30. Тестування ієрархії та base/override");
    Console.WriteLine("31. Варіант 1: Teacher, Assistant, Professor");
    Console.WriteLine("0. Вийти");
}

static void AddRegularStudent(StudentGroup group)
{
    group.AddMember(new Student(
        Read("ПІБ: "),
        DateTime.Today.AddYears(-18),
        Read("Email: "),
        Read("Нотатки: "),
        Read("Залікова: "),
        ReadDouble("Середній бал: "),
        "Активний"));
    Console.WriteLine("Студента додано.");
}

static void AddSpecialStudent(StudentGroup group)
{
    Console.WriteLine("1. Відмінник 2. Іноземний 3. Працюючий 4. Магістрант");
    var choice = Read("Тип: ");
    var name = Read("ПІБ: ");
    var record = Read("Залікова: ");
    var grade = ReadDouble("Середній бал: ");
    UniversityMember member = choice switch
    {
        "1" => new ExcellentStudent(name, DateTime.Today.AddYears(-19), "excellent@example.com", "Стабільно високі результати", record, grade, "Активний", "Олімпіади"),
        "2" => new ForeignStudent(name, DateTime.Today.AddYears(-20), "foreign@example.com", "Навчається за обміном", record, grade, "Активний", "Польща", "B2"),
        "3" => new WorkingStudent(name, DateTime.Today.AddYears(-21), "working@example.com", "Поєднує роботу і навчання", record, grade, "Активний", "Junior Developer", 20),
        _ => new GraduateStudent(name, DateTime.Today.AddYears(-22), "graduate@example.com", "Готує диплом", record, grade, "Активний", "Автоматизація навчання")
    };
    group.AddMember(member);
    Console.WriteLine("Учасника додано.");
}

static void ShowByType(StudentGroup group)
{
    Console.WriteLine("1. ExcellentStudent 2. ForeignStudent 3. WorkingStudent 4. GraduateStudent");
    var choice = Read("Тип: ");
    var text = choice switch
    {
        "1" => group.FormatMembers(group.GetMembersByType<ExcellentStudent>()),
        "2" => group.FormatMembers(group.GetMembersByType<ForeignStudent>()),
        "3" => group.FormatMembers(group.GetMembersByType<WorkingStudent>()),
        _ => group.FormatMembers(group.GetMembersByType<GraduateStudent>())
    };
    Console.WriteLine(text);
}

static void DemoInheritance(StudentGroup group)
{
    foreach (var member in group.Members)
    {
        member.Enroll();
        Console.WriteLine(member.GetInfo());
    }
}

static void DemoTeachers(StudentGroup group)
{
    var teacher = new Teacher("Гончар Олег Петрович", DateTime.Today.AddYears(-35), "teacher@example.com", "Куратор курсу", "ООП");
    var assistant = new Assistant("Мельник Анна Іванівна", DateTime.Today.AddYears(-27), "assistant@example.com", "Лабораторні заняття", "ООП", 12);
    var professor = new Professor("Коваль Степан Миронович", DateTime.Today.AddYears(-54), "professor@example.com", "Науковий керівник", "Архітектура ПЗ", "Доктор наук");
    group.AddMember(teacher);
    group.AddMember(assistant);
    group.AddMember(professor);
    Console.WriteLine(group.FormatMembers(group.GetMembersByType<Teacher>()));
}

static string Read(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static double ReadDouble(string prompt)
{
    var text = Read(prompt).Replace(',', '.');
    return double.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out var value)
        ? Math.Clamp(value, 0, 10)
        : 0;
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Enter...");
    Console.ReadLine();
}

