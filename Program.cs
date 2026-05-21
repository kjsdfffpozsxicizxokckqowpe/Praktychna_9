using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var group = DemoData.CreateGroup();
var notifications = new NotificationSystem();
var teacherHandlerAdded = false;

notifications.Subscribe(group);

Action<string> log = message => Console.WriteLine($"[LOG] {message}");
Func<Student, double> gradeSelector = student => student.AverageGrade;
Predicate<Student> excellentPredicate = student => student.AverageGrade >= 8;
Predicate<Student> debtorPredicate = student => student.AverageGrade < 6;
Func<StudentGroup, string> reportGenerator = currentGroup => currentGroup.GenerateShortReport();

while (true)
{
    PrintMenu(group);
    var choice = Read("Ваш вибір: ");

    switch (choice)
    {
        case "53":
            if (!teacherHandlerAdded)
            {
                notifications.AddTeacherWarningHandler(group);
                teacherHandlerAdded = true;
            }

            Console.WriteLine("Обробник сповіщення викладачу додано.");
            break;
        case "54":
            ApplyPredicateFilter(group, excellentPredicate, debtorPredicate);
            break;
        case "55":
            group.PerformOperationOnStudents(student => student.AverageGrade >= 0, student => log(student.ToString()));
            break;
        case "56":
            Console.WriteLine(group.GenerateReport(reportGenerator));
            break;
        case "57":
            DemonstrateEvents(group);
            break;
        case "58":
            PrintStudents(group.SortStudents(gradeSelector));
            break;
        case "59":
            DemonstrateCallbacks(group);
            break;
        case "60":
            Console.WriteLine(notifications.GetHistory());
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Пункти 1-52 належать попереднім практичним. У цій роботі активні пункти 53-60.");
            break;
    }

    Pause();
}

static void PrintMenu(StudentGroup group)
{
    if (!Console.IsOutputRedirected)
    {
        Console.Clear();
    }

    Console.WriteLine("Student Group Management System: делегати та події");
    Console.WriteLine($"Група: {group.Name}, студентів: {group.Students.Count}");
    Console.WriteLine("1-52. Пункти попередніх практичних");
    Console.WriteLine("53. Додати обробник події при зміні оцінки");
    Console.WriteLine("54. Застосувати фільтр через Predicate");
    Console.WriteLine("55. Виконати операцію над студентами через Action");
    Console.WriteLine("56. Згенерувати звіт через Func");
    Console.WriteLine("57. Продемонструвати систему подій");
    Console.WriteLine("58. Сортування студентів лямбда-виразами");
    Console.WriteLine("59. Тестування callback-механізмів");
    Console.WriteLine("60. Переглянути історію подій");
    Console.WriteLine("0. Вийти");
}

static void ApplyPredicateFilter(StudentGroup group, Predicate<Student> excellentPredicate, Predicate<Student> debtorPredicate)
{
    Console.WriteLine("1. Відмінники");
    Console.WriteLine("2. Боржники");
    var choice = Read("Фільтр: ");
    var result = choice == "2"
        ? group.FilterStudents(debtorPredicate)
        : group.FilterStudents(excellentPredicate);

    PrintStudents(result);
}

static void DemonstrateEvents(StudentGroup group)
{
    var student = new Student("Демонстраційний Студент Подій", DateTime.Now.ToString("HHmmssff"), 8.1);
    group.AddStudent(student);
    student.ChangeAverageGrade(5.5);
    group.RemoveStudent(student.RecordBookNumber);
    Console.WriteLine("Події StudentAdded, GradeChanged і StudentRemoved виконано.");
}

static void DemonstrateCallbacks(StudentGroup group)
{
    StudentOperation printStudent = student => Console.WriteLine($"Callback StudentOperation: {student}");
    GroupOperation buildReport = currentGroup => currentGroup.GenerateShortReport();

    group.ExecuteStudentOperation(printStudent);
    Console.WriteLine(group.ExecuteGroupOperation(buildReport));
}

static void PrintStudents(IReadOnlyList<Student> students)
{
    if (students.Count == 0)
    {
        Console.WriteLine("Студентів не знайдено.");
        return;
    }

    foreach (var student in students)
    {
        Console.WriteLine(student);
    }
}

static string Read(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Enter...");
    Console.ReadLine();
}
