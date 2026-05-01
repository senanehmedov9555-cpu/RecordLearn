using System;

public class Class1
{
    public string Name { get; init; } = "Senan";
}
#region record
public record MyRecord
{
    public MyRecord(string name, string surname, int age )
    {
        Name = name;
        Surname = surname;
        this.age = age;
    }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int age { get; set; }
}
#endregion

#region Shorthand declare
public record ShortRecord(string Name, string Surname, int age);


#endregion


