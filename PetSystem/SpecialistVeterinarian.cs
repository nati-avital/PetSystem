namespace PetSystem
{
    public class SpecialistVeterinarian :IVeterinarian
    {
        private string name;
        private string specialty;

        public SpecialistVeterinarian(string name, string specialty)
        {
            this.name = name;
            this.specialty = specialty;
        }

        public string GetName() => name;

        public string ExaminePet(Pet pet)
        {
            return $"Dr. {name} (Specialty: {specialty}) is performing a specialized examination on {pet.GetName()} the {pet.GetSpecies()}.";
        }
    }
}
