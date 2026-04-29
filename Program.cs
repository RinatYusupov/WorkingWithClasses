using System;

namespace HomeWork_WorkingWithClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player("Caster", 44, "male");
            player.ShowInfo();

            Console.ReadKey();
        }
    }

    class Player
    {
        private string _name;
        private int _age;
        private string _sex;

        public Player(string name, int age, string sex)
        {
            _name = name;
            _age = age;
            _sex = sex;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Имя - {_name}\nВозраст - {_age}\nПол - {_sex}");
        }
    }
}