using Kurs.ApkaKonsolowaJeden.Enums;

namespace Kurs.ApkaKonsolowaJeden.Entities;

public class Dog : BaseEntity
{
    
    public Dog(AnimalSpiece animalspiece, string name, int age, bool isanimalhighlighted) : base(animalspiece, name, age, isanimalhighlighted)
    {
        
    }

    public override void CharactericalBehavior()
    {
        Console.WriteLine("Machanie ogonem");
    }
}