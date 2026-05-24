namespace PetSystem
{  //Extends the Pet base class specifically for cats. It introduces a unique color property and implements
   //the abstract methods to return cat-specific sounds ("meow") and diet preferences.
    public class Cat : Pet
    {
        private string color;
        public Cat(string name, int age, string color) : base(name, age, "Cat")
        {
            this.color = color;
        }

        #region function
        public override string MakeSound()
        {
            return "Cat meow";
        }

        public override string Eat()
        {
            return "Cat's food";
        }
        public string GetColor() => color;
        #endregion

    }

}
