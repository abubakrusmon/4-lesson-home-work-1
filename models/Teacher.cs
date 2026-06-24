namespace models;

public class Teacher : Person
{
    public Teacher(string Name) : base(Name)
    {
        
    }
    public void Explain()
    {
        System.Console.WriteLine("The teacher is explaining");
    }
}