namespace OOP_Demo_Custom
{
    public abstract class Animal
    {
        public string Name { get; set; }   // Інкапсуляція
        public int Age { get; set; }

        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public Animal(string name)
        {
            Name = name;
            Age = 1;
        }

        public abstract string Speak();   // Абстракція + поліморфізм
    }
}
