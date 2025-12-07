using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp41
{
    public interface IPriceable
    {
        decimal GetPrice();
    }

    public interface IWarrantyable
    {
        int GetWarrantyMonths();
    }
    public class Phone : IPriceable, IWarrantyable
    {
        private decimal price;
        private int warrantyMonths;

        public Phone(decimal price, int warrantyMonths)
        {
            this.price = price;
            this.warrantyMonths = warrantyMonths;
        }

        public decimal GetPrice() => price;
        public int GetWarrantyMonths() => warrantyMonths;
    }

    public class Laptop : IPriceable
    {
        private decimal price;

        public Laptop(decimal price)
        {
            this.price = price;
        }

        public decimal GetPrice() => price;
    }

    class Program
    {
        static void Main(string[] args)
        {
            IPriceable[] products = new IPriceable[3];
            products[0] = new Phone(50000, 24);
            products[1] = new Laptop(80000);
            products[2] = new Phone(30000, 12);
            decimal totalPrice = 0;
            Console.WriteLine("Информация о товарах:");
            for (int i = 0; i < products.Length; i++)
            {
                totalPrice += products[i].GetPrice();

                if (products[i] is IWarrantyable warrantyProduct)
                {
                    Console.WriteLine($"Товар {i + 1}: Гарантия {warrantyProduct.GetWarrantyMonths()} месяцев");
                }
                else
                {
                    Console.WriteLine($"Товар {i + 1}: Без гарантии");
                }
            }

            Console.WriteLine($"\nОбщая стоимость всех товаров: {totalPrice}");
            Console.ReadKey();
        }
    }
}
