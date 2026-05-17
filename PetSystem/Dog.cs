namespace PetSystem
{
    public class Dog : Pet
    {
        private string breed;
        public Dog(string name, int age, string Breed) : base(name, age, "Dog")
        {
            this.breed = Breed;
        }

        #region function
        public override string MakeSound()
        {
            return "Dogs bark";
        }

        public override string Eat()
        {
            return "Dog's food";
        }
        #endregion
    }
}