//Task3
public class Student
{
    private string Name;
    private int Age;
    public Student(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public bool IsAdult()
    {
        return Age >= 18;
    }
}