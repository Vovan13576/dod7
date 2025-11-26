namespace OOP_Demo_Custom
{
    public class Cat : Animal
    {
        public Cat(string name, int age) : base(name, age) { }

        public override string Speak()
        {
            return "Мяу!";
        }
    }
}
