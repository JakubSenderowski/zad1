namespace Animal.cs;

public class Animal
{
     private string _name;
     private int _age;

     public Animal(string name, int age)
     {
          _name = name;
          _age = age;
     }

     public void CharacteristicBehavior(string behavior)
     {
          Console.WriteLine(behavior);
     }
}