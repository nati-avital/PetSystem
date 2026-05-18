namespace PetSystem
{
    public class GeneralVeterinarian : IVeterinarian
    {// A standard vet that implements IVeterinarian. Its examination method outputs a basic,
     // routine checkup message for whatever pet is brought in.
        private string name;

        public GeneralVeterinarian(string name)
        {
            this.name = name;
        }

        public string GetName() => name;

        public string ExaminePet(Pet pet)
        {
            return $"Dr. {name} is performing a general examination on {pet.GetName()} the {pet.GetSpecies()}.";
        }
    }
}
