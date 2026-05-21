using System.Text;

static class DemoData
{
    public static StudentGroup CreateGroup()
    {
        var group = new StudentGroup("КН-31");
        group.AddMember(new Student("Куцевич Андрій Сергійович", new DateTime(2007, 4, 12), "kutsevych@example.com", "Звичайний студент", "12345678", 8.4, "Активний"));
        group.AddMember(new ExcellentStudent("Петренко Іван Олегович", new DateTime(2006, 5, 10), "petrenko@example.com", "Відмінник", "87654321", 9.7, "Активний", "Конкурс програмування"));
        group.AddMember(new ForeignStudent("Новак Адам Янушевич", new DateTime(2005, 7, 8), "novak@example.com", "Іноземний студент", "11223344", 8.1, "Активний", "Польща", "B2"));
        group.AddMember(new WorkingStudent("Шевченко Марія Ігорівна", new DateTime(2004, 2, 21), "shevchenko@example.com", "Працює в ІТ", "44332211", 7.8, "Активний", "QA Engineer", 24));
        group.AddMember(new GraduateStudent("Мороз Денис Артемович", new DateTime(2003, 11, 3), "moroz@example.com", "Магістрант", "55667788", 9.1, "Активний", "Поліморфізм у навчальних системах"));
        return group;
    }
}

