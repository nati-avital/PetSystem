namespace PetSystem
{
    public class SpecialistVeterinarian :IVeterinarian
    { // An advanced vet that also implements IVeterinarian but adds a specific specialty field (like Cardiology).
      // Its examination method reflects a highly targeted, specialized medical checkup.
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
