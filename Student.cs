sealed class Student
{
    public Student(string fullName, string recordBookNumber, double averageGrade)
    {
        FullName = fullName;
        RecordBookNumber = recordBookNumber;
        AverageGrade = Math.Clamp(Math.Round(averageGrade, 2), 0, 10);
    }

    public event EventHandler<GradeChangedEventArgs>? AverageGradeChanged;

    public string FullName { get; set; }
    public string RecordBookNumber { get; }
    public double AverageGrade { get; private set; }

    public void ChangeAverageGrade(double newGrade)
    {
        var oldGrade = AverageGrade;
        AverageGrade = Math.Clamp(Math.Round(newGrade, 2), 0, 10);
        AverageGradeChanged?.Invoke(this, new GradeChangedEventArgs(this, oldGrade, AverageGrade));
    }

    public override string ToString()
    {
        return $"{RecordBookNumber} | {FullName} | {AverageGrade:F2}";
    }
}
