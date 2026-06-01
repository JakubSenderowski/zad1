using Kurs.ApkaKonsolowaJeden.Enums;

namespace Kurs.ApkaKonsolowaJeden.Entities;

public class Cat : BaseEntity
{

    
    public Cat(AnimalSpiece animalspiece, string name, int age, bool isanimalhighlighted) : base(animalspiece, name, age, isanimalhighlighted)
    {
       
    }

    public override void CharactericalBehavior()
    {
        Console.WriteLine("Ciche pomrukiwanie");
    }
}