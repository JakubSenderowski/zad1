using Kurs.ApkaKonsolowaJeden.Entities;
using Kurs.ApkaKonsolowaJeden.Enums;

Shelter shelter = new Shelter();

shelter.AddAnimal(new Dog(AnimalSpiece.Dog, "Reksio", 1, true)); 
shelter.AddAnimal(new Dog(AnimalSpiece.Dog, "Suczka", 3, false)); 
shelter.AddAnimal(new Dog(AnimalSpiece.Dog, "Suczka", 6, true)); 
shelter.AddAnimal(new Dog(AnimalSpiece.Dog, "Suczka", 9, false)); 
shelter.AddAnimal(new Dog(AnimalSpiece.Dog, "Suczka", 12, false)); 
shelter.AddAnimal(new Parrot(AnimalSpiece.Parrot, "Skrzydlata", 15, false));

// shelter.DisplayCharacteristicBehavior();

// if (shelter.FindAnimalByName("Witt"))
// {
//     Console.WriteLine("Znaleziono zwierzątko");
// }
// else
// {
//     Console.WriteLine("Nie znaleziono zwierzątka");
// }

// shelter.DeleteAnimalByName("Suczka");
// shelter.DisplayAnimalInfo();

// shelter.DisplayEveryAnimalBySpecies();

shelter.DisplayOldestAnimal();
shelter.DisplayAllAnimalsAboveAge(11);
shelter.DisplayHighLightedAniamals();