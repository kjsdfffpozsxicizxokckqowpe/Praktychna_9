sealed class StudentEventArgs : EventArgs
{
    public StudentEventArgs(Student student, string action)
    {
        Student = student;
        Action = action;
        Time = DateTime.Now;
    }

    public Student Student { get; }
    public string Action { get; }
    public DateTime Time { get; }
}

sealed class GradeChangedEventArgs : EventArgs
{
    public GradeChangedEventArgs(Student student, double oldGrade, double newGrade)
    {
        Student = student;
        OldGrade = oldGrade;
        NewGrade = newGrade;
        Time = DateTime.Now;
    }

    public Student Student { get; }
    public double OldGrade { get; }
    public double NewGrade { get; }
    public DateTime Time { get; }
}

sealed class GroupReportEventArgs : EventArgs
{
    public GroupReportEventArgs(string report)
    {
        Report = report;
        Time = DateTime.Now;
    }

    public string Report { get; }
    public DateTime Time { get; }
}
