namespace OOP_Demo_Custom
{
    public class Dog : Animal
    {
        public Dog(string name, int age) : base(name, age) { }

        public override string Speak()
        {
            return "Гав-гав!";
        }
    }
}
