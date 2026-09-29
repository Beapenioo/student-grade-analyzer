class GradeMonitor
{

    public event Action<Student>? OnStudentFailing;

    public void Warning(Student student)
    {
        if (student.isFailed())
        {
            OnStudentFailing?.Invoke(student);
        }
    }
}