using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp42
{
    using System;

    public interface IAttackable
    {
        void Attack();
    }

    public interface IHealable
    {
        void Heal();
    }

    public class Warrior : IAttackable
    {
        public void Attack()
        {
            Console.WriteLine("Воин атакует мечом!");
        }
    }

    public class Mage : IAttackable, IHealable
    {
        public void Attack()
        {
            Console.WriteLine("Маг атакует магическим шаром!");
        }

        public void Heal()
        {
            Console.WriteLine("Маг лечит союзника!");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            IAttackable[] attackers = new IAttackable[2];
            attackers[0] = new Warrior();
            attackers[1] = new Mage();

            Console.WriteLine("Все, кто умеет атаковать:");
            foreach (var attacker in attackers)
            {
                attacker.Attack();
            }

            Console.WriteLine("\nВсе, кто умеет лечить:");
            object[] characters = new object[2];
            characters[0] = new Warrior();
            characters[1] = new Mage();
            foreach (var character in characters)
            {
                if (character is IHealable healer)
                {
                    healer.Heal();
                }
            }
            Console.ReadKey();
        }
    }
}