//Base class (parent class)

public class Animals
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Animals(string name, int age)
    {
        Name = name;
        Age = age;

    }

    public virtual void MakeSound()
    {
        Console.WriteLine($"{Name} make sound");

    }

    public void Sleep()
    {
        Console.WriteLine($"{Name} is sleep");

    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name : {Name}, Age : {Age}");

    }

}

public class Dog : Animals
{
    public string Breed { get; set; }
    public Dog(string name, int age, string breed) : base(name, age)
    {
        Breed = breed;
    }

    //overide method dari parent class
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says : woof! woof!");
    }

    public void Fetch()
    {
        Console.WriteLine($"{Name} is fetvhin the ball");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo(); //untuk memanggil method parent
        Console.WriteLine($"Beed : {Breed}");
    }

}