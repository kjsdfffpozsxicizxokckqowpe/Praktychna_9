static class DemoData
{
    public static StudentGroup CreateGroup()
    {
        var group = new StudentGroup("КН-51");
        group.AddStudent(new Student("Куцевич Андрій Сергійович", "12345678", 9.4));
        group.AddStudent(new Student("Петренко Іван Олегович", "87654321", 7.2));
        group.AddStudent(new Student("Мельник Олена Ігорівна", "11223344", 5.8));
        return group;
    }
}
