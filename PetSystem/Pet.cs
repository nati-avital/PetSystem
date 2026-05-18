namespace PetSystem
{//The core blueprint for all animals in the clinic. It manages shared data like name, age, and species, while enforcing strict rules by forcing all derived
 //animal classes to implement their own MakeSound() and Eat() methods.
    public abstract class Pet
    {
        #region var
        private string name;
        private int age;
        protected string species;
        #endregion

        #region C'tor
        public Pet(string name, int age, string species)
        {
            this.name = name;
            this.age = age;
            this.species = species;
        }
        #endregion

        #region functions
        public string GetName()
        {
            return name;
        }
        public int GetAge()
        {
            return age;
        }
        public string GetSpecies()
        {
            return species;
        }
        public abstract string MakeSound();

        public abstract string Eat();
        #endregion
    }
}