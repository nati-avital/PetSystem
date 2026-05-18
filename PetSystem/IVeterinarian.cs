namespace PetSystem
{
    //Defines the required behavior for all vets in the system. Any class implementing this interface must provide a way to get the vet's name
    //and execute an ExaminePet routine on a given pet.
    public interface IVeterinarian
    {
        string GetName();
        string ExaminePet(Pet pet);
    }
}
