using System;

public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Not virtual → children can't override it. That's all "cannot be overridden" means.
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}'s salary info is confidential.");
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Teacher teaches in Nepali");
    }
}

public class EnglishTeacher : Teacher
{
    // Inherits Teaching() as-is — no override required
}