using System.Text;

sealed class StudentGroup
{
    private readonly List<Student> _students = [];

    public StudentGroup(string name)
    {
        Name = name;
    }

    public event EventHandler<StudentEventArgs>? StudentAdded;
    public event EventHandler<StudentEventArgs>? StudentRemoved;
    public event EventHandler<GradeChangedEventArgs>? GradeChanged;
    public event EventHandler<GroupReportEventArgs>? ReportGenerated;

    public string Name { get; }
    public IReadOnlyList<Student> Students => _students;

    public void AddStudent(Student student)
    {
        _students.Add(student);
        student.AverageGradeChanged += OnStudentAverageGradeChanged;
        StudentAdded?.Invoke(this, new StudentEventArgs(student, "Додано"));
    }

    public bool RemoveStudent(string recordBookNumber)
    {
        var student = _students.FirstOrDefault(item => item.RecordBookNumber == recordBookNumber);
        if (student is null)
        {
            return false;
        }

        student.AverageGradeChanged -= OnStudentAverageGradeChanged;
        _students.Remove(student);
        StudentRemoved?.Invoke(this, new StudentEventArgs(student, "Видалено"));
        return true;
    }

    public void PerformOperationOnStudents(Func<Student, bool> predicate, Action<Student> action)
    {
        foreach (var student in _students.Where(predicate))
        {
            action(student);
        }
    }

    public List<Student> FilterStudents(Predicate<Student> predicate)
    {
        return _students.Where(student => predicate(student)).ToList();
    }

    public List<Student> SortStudents(Func<Student, double> selector, bool descending = true)
    {
        return descending
            ? _students.OrderByDescending(selector).ToList()
            : _students.OrderBy(selector).ToList();
    }

    public string GenerateReport(Func<StudentGroup, string> reportGenerator)
    {
        var report = reportGenerator(this);
        ReportGenerated?.Invoke(this, new GroupReportEventArgs(report));
        return report;
    }

    public string ExecuteGroupOperation(GroupOperation operation)
    {
        return operation(this);
    }

    public void ExecuteStudentOperation(StudentOperation operation)
    {
        foreach (var student in _students)
        {
            operation(student);
        }
    }

    public string GenerateShortReport()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Група: {Name}");
        builder.AppendLine($"Кількість студентів: {_students.Count}");
        builder.AppendLine($"Середній бал групи: {(_students.Count == 0 ? 0 : _students.Average(student => student.AverageGrade)):F2}");

        foreach (var student in _students)
        {
            builder.AppendLine(student.ToString());
        }

        return builder.ToString();
    }

    private void OnStudentAverageGradeChanged(object? sender, GradeChangedEventArgs args)
    {
        GradeChanged?.Invoke(this, args);
    }
}
