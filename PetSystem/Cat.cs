namespace PetSystem
{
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
        #endregion

    }

}
