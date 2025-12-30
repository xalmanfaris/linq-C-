using System;
using System.Collections.Generic;
using System.Linq;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

class Program
{
    static void Main()
    {
    
        List<Person> people = new List<Person>
        {
            new Person { Name = "Shafi", Age = 30, City = "kottakkal" },
            new Person { Name = "salman", Age = 22, City = "koomanna" },
            new Person { Name = "badhsha", Age = 28, City = "pattambi" },
            new Person { Name = "rabeeh", Age = 35, City = "calicut" },
            new Person { Name = "hisham", Age = 24, City = "kottakkal" }
        };

    
        var result = people
            .Where(p => p.Age > 25 && p.City == "kottakkal")
            .Select(p => new { p.Name, p.Age });

      
        foreach (var person in result)
        {
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
        }
    }
}
