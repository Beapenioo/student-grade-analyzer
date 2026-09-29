class Student
{
    public string Name { get; private set; }
    public int StudentNumber { get; private set; }

    List<double> Grades = new List<double>();

    public Student(string name, int stNum)
    {
        Name = name;
        StudentNumber = stNum;
    }
    public override string ToString()
    {
        return $"Name: {Name}, Student Number: {StudentNumber}";
    }
    public void AddGrades(double grade)
    {
        Grades.Add(grade);
    }
    public double Average()
    {
        double average, sum = 0;

        foreach (double n in Grades)
        {
            sum += n;
        }
        average = sum / Grades.Count;

        return average;
    }

    public bool isFailed()
    {
        return Average() < 50 ? true : false;
    }
}