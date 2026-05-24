namespace PetSystem
{ //Extends the Pet base class specifically for dogs.
  //It adds a breed property and handles the dog-specific implementations for barking and dog food.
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
        public string GetBreed() => breed;
        #endregion
    }
}