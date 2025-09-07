class Student
{
    //properties
    public string Name;
    public int Age;
    public string StudentID;
    private double gpa; // private field

    //cunstructor
    // adalah metode khusu yangg di panggil secara otomatis
    // ketika sebuah object dari sebuah kelas di buat

    //karakteristik
    // Nama konstruktor sama persis denggan nama kelas

    public Student(string name, int age, string studentID)
    {
        Name = name;
        Age = age;
        StudentID = studentID;

    }

    //methods
    public void DisplayInfo()
    {
        Console.WriteLine($"Name : {Name}");
        Console.WriteLine($"Age : {Age}");
        Console.WriteLine($"StudentID : {StudentID}");
        Console.WriteLine($"gpa : {gpa}");
    }

    public void SetGpa(double newGpa)
    {
        if (newGpa >= 0.0 && newGpa <= 4.0)
        {
            gpa = newGpa;
        }
        else
        {
            Console.WriteLine("GPA harus antara 0.0 dan 4.0");
        }
    }

    public double GetGpa()
    {
        return gpa;
    }


}