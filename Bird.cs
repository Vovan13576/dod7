namespace OOP_Demo_Custom
{
    public class Bird : Animal
    {
        public Bird(string name) : base(name) { }

        public override string Speak()
        {
            return "Кар-Кар!";
        }
    }
}
