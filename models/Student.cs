namespace models;

public class Student : Person
{
    public Student(string Name) : base (Name)
    {
    } 
    public void Study()
    {
        System.Console.WriteLine("The student is studying");
    }
}