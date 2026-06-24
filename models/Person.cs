namespace models;

public class Person
{
    public string? Name {get;set;}

    public Person(string Name)
    {
        this.Name = Name;
    }
    public override string ToString()
    {
        return Name;
    }
}