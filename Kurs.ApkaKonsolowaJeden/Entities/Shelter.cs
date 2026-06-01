using Kurs.ApkaKonsolowaJeden.Enums;

namespace Kurs.ApkaKonsolowaJeden.Entities;

public class Shelter
{
    private List<BaseEntity> animals = new (); 
    
    public Shelter()
    {
        
    }

    public void AddAnimal(BaseEntity animal)
    {
        animals.Add(animal);
    }

    public void DisplayAnimalInfo()
    {
        foreach (BaseEntity info in animals)
        {
            Console.WriteLine($"Imie: {info._name} - Wiek: {info._age} lat.");
            
        }
        Console.WriteLine("-------------");
    }

    public void DisplayCharacteristicBehavior()
    {
        foreach (BaseEntity info in animals)
        {
            info.CharactericalBehavior();
        }
    }

    public bool FindAnimalByName(string name)
    {
        foreach (BaseEntity info in animals)
        {
            if (info._name == name)
            {
                return true;
                
            }
        }
        return false;
    }

    public void DeleteAnimalByName(string name)
    {
        for (var i = animals.Count - 1; i >= 0; i--)
        {
            BaseEntity animal = animals[i]; //Indeks[i] zwierzęcia

            if (animal._name == name)
            {
                animals.Remove(animal);
            }
        }
    }

    public void DisplayEveryAnimalBySpecies()
    {
        Dictionary<AnimalSpiece, int> animalCount = new Dictionary<AnimalSpiece, int>();
        
        foreach (BaseEntity info in animals)
        {
            animalCount.TryGetValue(info._animalSpiece, out int value);
            animalCount[info._animalSpiece] = value + 1;

        }

        foreach (AnimalSpiece result in animalCount.Keys)
        {
            Console.WriteLine($"Gatunek: {result}  {animalCount[result]}");
        }
    }

    public void DisplayOldestAnimal()
    {
        var initialValue = 0;
        foreach (BaseEntity info in animals)
        {
            if (info._age > initialValue)
            {
                initialValue = info._age;
            }
            
        }
        Console.WriteLine($"Najstarszy wiek zwierzaka: {initialValue}");
    }

    public void DisplayAllAnimalsAboveAge(int age)
    {
        foreach (BaseEntity info in animals)
        {
            if (info._age > age )
            {
                Console.WriteLine(info._age);
            }
        }
    }

    public void DisplayHighLightedAniamals()
    {
        foreach (BaseEntity info in animals)
        {
            if (info._isAnimalHighLighted)
            {
                Console.WriteLine($"Wyróżnione zwierzak: Gatuenk - {info._animalSpiece} - Imię: {info._name} - Wiek: {info._age} ");
            }
        }
    }
}