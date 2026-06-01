using Kurs.ApkaKonsolowaJeden.Enums;

namespace Kurs.ApkaKonsolowaJeden.Entities;

public abstract class BaseEntity
{
    public string _name;
    public int _age;
    public AnimalSpiece _animalSpiece;
    public bool _isAnimalHighLighted;
    public BaseEntity(AnimalSpiece animalspiece, string name, int age, bool isAnimalHighLighted)
    {
        _name = name;
        _age = age;
        _animalSpiece = animalspiece;
        _isAnimalHighLighted = isAnimalHighLighted;
    }

    public abstract void CharactericalBehavior();
}