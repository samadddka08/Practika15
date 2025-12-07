using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp39
{
    public interface IWorkable
    {
        void Work();
    }

    public interface IRechargeable
    {
        void Recharge();
    }

    public class Robot : IWorkable, IRechargeable
    {
        public string Name { get; }
        public int Energy { get; private set; }

        public Robot(string name, int initialEnergy = 100)
        {
            Name = name;
            if (initialEnergy < 0)
                Energy = 0;
            else if (initialEnergy > 100)
                Energy = 100;
            else
                Energy = initialEnergy;
        }

        public void Work()
        {
            Energy -= 20;
            if (Energy < 0)
                Energy = 0;

            Console.WriteLine($"{Name} работает. Энергия: {Energy}");
        }

        public void Recharge()
        {
            Energy += 50;
            if (Energy > 100)
                Energy = 100;

            Console.WriteLine($"{Name} заряжается. Энергия: {Energy}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1: Роботы на заводе");

            Robot robot = new Robot("Робот-1", 100);
            robot.Work();
            robot.Work();
            robot.Recharge();
            robot.Work();
            Console.ReadKey();
        }
    }
}
