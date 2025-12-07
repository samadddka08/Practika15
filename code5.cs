using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp43
{
    public interface IBankAccountOperations
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
    }

    public interface ITransferable
    {
        void TransferTo(IBankAccountOperations targetAccount, decimal amount);
    }
    public class BankAccount : IBankAccountOperations, ITransferable
    {
        public string AccountNumber { get; }
        public decimal Balance { get; private set; }

        public BankAccount(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма для внесения должна быть положительной");
                return;
            }

            Balance += amount;
            Console.WriteLine($"На счёт {AccountNumber} внесено {amount}. Баланс: {Balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма для снятия должна быть положительной");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств на счёте {AccountNumber}");
                return;
            }

            Balance -= amount;
            Console.WriteLine($"Со счёта {AccountNumber} снято {amount}. Баланс: {Balance}");
        }

        public void TransferTo(IBankAccountOperations targetAccount, decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма перевода должна быть положительной");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств для перевода со счёта {AccountNumber}");
                return;
            }

            Console.WriteLine($"\nНачинаем перевод {amount} со счёта {AccountNumber}");
            Withdraw(amount);
            targetAccount.Deposit(amount);
            Console.WriteLine("Перевод выполнен успешно");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 5: Банк и переводы");

            BankAccount account1 = new BankAccount("12345", 1000);
            BankAccount account2 = new BankAccount("67890", 500);

            Console.WriteLine("Начальные балансы:");
            Console.WriteLine($"Счёт {account1.AccountNumber}: {account1.Balance}");
            Console.WriteLine($"Счёт {account2.AccountNumber}: {account2.Balance}");
            Console.WriteLine("\nВыполняем перевод 300 со счёта 12345 на счёт 67890");
            account1.TransferTo(account2, 300);

            Console.WriteLine("\nИтоговые балансы:");
            Console.WriteLine($"Счёт {account1.AccountNumber}: {account1.Balance}");
            Console.WriteLine($"Счёт {account2.AccountNumber}: {account2.Balance}");

            Console.WriteLine("\nДемонстрация проверок:");
            Console.WriteLine("Попытка перевода отрицательной суммы:");
            account1.TransferTo(account2, -100);

            Console.WriteLine("\nПопытка перевода суммы больше баланса:");
            account1.TransferTo(account2, 2000);

            Console.ReadKey();
        }
    }
}
