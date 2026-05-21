using System.Text;

sealed class NotificationSystem
{
    private readonly List<string> _history = [];

    public void Subscribe(StudentGroup group)
    {
        group.StudentAdded += OnStudentChanged;
        group.StudentRemoved += OnStudentChanged;
        group.GradeChanged += OnGradeChanged;
        group.ReportGenerated += OnReportGenerated;
    }

    public void AddTeacherWarningHandler(StudentGroup group)
    {
        group.GradeChanged += (_, args) =>
        {
            if (args.NewGrade < 6)
            {
                _history.Add($"[{DateTime.Now:HH:mm:ss}] Сповіщення викладачу: низький бал у {args.Student.FullName}");
            }
        };
    }

    public string GetHistory()
    {
        if (_history.Count == 0)
        {
            return "Історія подій порожня.";
        }

        var builder = new StringBuilder();
        foreach (var record in _history)
        {
            builder.AppendLine(record);
        }

        return builder.ToString();
    }

    private void OnStudentChanged(object? sender, StudentEventArgs args)
    {
        _history.Add($"[{args.Time:HH:mm:ss}] {args.Action}: {args.Student.FullName}");
    }

    private void OnGradeChanged(object? sender, GradeChangedEventArgs args)
    {
        _history.Add($"[{args.Time:HH:mm:ss}] Оцінку змінено: {args.Student.FullName}, {args.OldGrade:F2} -> {args.NewGrade:F2}");
    }

    private void OnReportGenerated(object? sender, GroupReportEventArgs args)
    {
        _history.Add($"[{args.Time:HH:mm:ss}] Звіт згенеровано, символів: {args.Report.Length}");
    }
}
