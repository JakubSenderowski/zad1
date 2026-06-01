using Kurs.ApkaKonsolowaJeden.Enums;

namespace Kurs.ApkaKonsolowaJeden.Entities;

public class Parrot : BaseEntity
{

    
    public Parrot(AnimalSpiece animalspiece, string name, int age, bool isanimalhighlighted) : base(animalspiece, name, age, isanimalhighlighted)
    {
       
    }

    public override void CharactericalBehavior()
    {
        Console.WriteLine("Tupot skrzydeł");
    }
}