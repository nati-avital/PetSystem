using PetSystem;

public class PetClinic
{ //The entry point of the application. It sets up mock data using polymorphic lists of pets and vets, then runs nested loops to dynamically simulate every vet examining every pet,
  //proving the system's logic works smoothly.
    public static void Main(string[] args)
    {
        List<Pet> pets = new List<Pet>
        {
            new Dog("Papi", 3, "Amstaff"),
            new Cat("Mami", 5, "Black")
        };

        List<IVeterinarian> clinicVets = new List<IVeterinarian>
        {
            new GeneralVeterinarian("Dan"),
            new SpecialistVeterinarian("Sarah", "Cardiology")
        };
        Console.WriteLine("Welcome to the Pet Clinic \n");

        foreach (Pet pet in pets)
        {
            Console.WriteLine("\nPatient Info:");
            Console.WriteLine($"Name: {pet.GetName()}, Age: {pet.GetAge()}, Species: {pet.GetSpecies()}");
            Console.WriteLine($"Sound: {pet.MakeSound()}");
            Console.WriteLine($"Diet: {pet.Eat()} \n");
            Console.WriteLine("Examinations:");

            foreach (IVeterinarian vet in clinicVets)
                Console.WriteLine(vet.ExaminePet(pet));
        }
    }
}