using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp40
{
    public interface ITurnable
    {
        void TurnOn();
        void TurnOff();
    }

    public interface ILevelSettable
    {
        void SetLevel(int level);
    }
    public class Lamp : ITurnable, ILevelSettable
    {
        private int level;

        public void TurnOn()
        {
            level = 100;
            Console.WriteLine($"Лампа включена. Уровень: {level}");
        }

        public void TurnOff()
        {
            level = 0;
            Console.WriteLine($"Лампа выключена. Уровень: {level}");
        }

        public void SetLevel(int newLevel)
        {
            if (newLevel < 0)
                level = 0;
            else if (newLevel > 100)
                level = 100;
            else
                level = newLevel;

            Console.WriteLine($"Установлен уровень лампы: {level}");
        }
    }

    public class Fan : ITurnable
    {
        public void TurnOn()
        {
            Console.WriteLine("Вентилятор включен");
        }

        public void TurnOff()
        {
            Console.WriteLine("Вентилятор выключен");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ITurnable[] devices = new ITurnable[2];
            devices[0] = new Lamp();
            devices[1] = new Fan();

            Console.WriteLine("\nВключение и выключение всех устройств:");
            foreach (var device in devices)
            {
                device.TurnOn();
                device.TurnOff();
                Console.WriteLine();
            }
            Console.WriteLine("Дополнительные действия с лампой:");
            Lamp lamp = new Lamp();
            lamp.TurnOn();
            lamp.SetLevel(30);
            lamp.TurnOff();
            Console.ReadKey();
        }
    }
}
