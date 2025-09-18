//Task8
public record PersonRecord
{
    public string Name;
    public int Age;
    public PersonRecord(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public bool IsAdult()
    {
        return Age >= 18;
    }
}