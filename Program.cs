
using System.IO.Compression;

Repository<Student> students = new Repository<Student>();

Student student1 = new Student("Ali", 23);
student1.AddGrades(50);
student1.AddGrades(60);
student1.AddGrades(70);
students.Add(student1);


Student student2 = new Student("Veli", 24);
student2.AddGrades(60);
student2.AddGrades(70);
student2.AddGrades(80);
students.Add(student2);



Student student3 = new Student("Kazım", 25);
student3.AddGrades(20);
student3.AddGrades(30);
student3.AddGrades(40);
students.Add(student3);



Student student4 = new Student("Selim", 26);
student4.AddGrades(50);
student4.AddGrades(60);
student4.AddGrades(70);
students.Add(student4);



Student student5 = new Student("Tunç", 27);
student5.AddGrades(35);
student5.AddGrades(45);
student5.AddGrades(45);
students.Add(student5);



List<Student> tersOrtalama = students.GetAll().OrderByDescending(n => n.Average()).ToList();
List<Student> kalanlar = students.GetAll().Where(n => n.isFailed()).ToList();
List<Student> gecenler = students.GetAll().Where(n => n.isFailed() == false).ToList();
List<String> isimler = students.GetAll().Select(n => n.Name).ToList();
var gruplar = students.GetAll().GroupBy(n => n.isFailed() == true ? "Kalanlar" : "Geçenler");

double toplam = students.GetAll().Sum(n => n.Average());
double genelOrt = toplam / students.GetAll().Count;

Student enYuksekAlan = students.GetAll().OrderByDescending(n => n.Average()).First();

GradeMonitor gm = new GradeMonitor();
gm.OnStudentFailing += (st) => Console.WriteLine("Student is failed");
gm.Warning(student5);

foreach (Student n in tersOrtalama)
    Console.WriteLine(n);

foreach (Student n in kalanlar)
    Console.WriteLine(n);

foreach (Student n in gecenler)
    Console.WriteLine(n);

foreach (String n in isimler)
    Console.WriteLine(n);

Console.WriteLine(enYuksekAlan);

foreach (var grup in gruplar)
{
    Console.WriteLine(grup.Key);

    foreach (Student n in grup)
        Console.WriteLine(n);
}