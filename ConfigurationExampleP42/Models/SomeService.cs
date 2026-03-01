using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationExampleP42.Models;

public class SomeService
{
    public SomeService()
    {
    }

    public SomeService(string name, int value)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; set; }
    public int Value { get; set; }





    public void PrintInfo()
    {
        Console.WriteLine($"Name: {Name}, Value: {Value}");
    }
}
