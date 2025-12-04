using DZ.classes;
using DZ.enums;
using DZ.atributes;

namespace DZ
{
    class Program
    {
        static void Main(string[] args)
        {
            //Упр.13.1
            Console.WriteLine("Упражнение 13.1");
            BankAccount account = new BankAccount("ACC123", 5000m, AccountType.Saving);
            account.HolderName = "Иван Иванов";
            Console.WriteLine("1. Свойства только для чтения:");
            Console.WriteLine($"Номер: {account.AccountNumber}");
            Console.WriteLine($"Тип: {account.AccountType}");
            Console.WriteLine($"Баланс: {account.Balance}");
            Console.WriteLine($"\n2. Владелец (до): {account.HolderName}");
            account.HolderName = "Иван Сидоров";
            Console.WriteLine($"Владелец (после): {account.HolderName}");

            BankTransaction trans = new BankTransaction(1000m);
            Console.WriteLine($"\n3. Транзакция: {trans.TransactionDate} - {trans.Amount}");
            //Упр.13.2
            Console.WriteLine("Упражнение 13.2");
            Console.WriteLine("\n4. Индексатор для транзакций:");
            account.Deposit(1000m);
            account.Withdraw(500m);
            Console.WriteLine($"Транзакция 0: {account[0]}");
            Console.WriteLine($"Транзакция 1: {account[1]}");
            Console.WriteLine($"Транзакция 2: {account[2]}");
            try
            {
                Console.WriteLine($"Транзакция 10: {account[10]}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: индекс за пределами списка транзакций");
            }
            //ДЗ 13.1 и 14.1
            Console.WriteLine("ДЗ 13.1");
            BuildingSeven building = new BuildingSeven(45.5, 15, 120, 4);

            Console.WriteLine("Информация о здании");
            Console.WriteLine(building.ToString());
            Console.WriteLine();
            Console.WriteLine("=== Расчетные показатели ===");
            Console.WriteLine($"Высота этажа: {building.GetFloorHeight():F2} м");
            Console.WriteLine($"Квартир в подъезде: {building.GetApartmentCountPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {building.GetApartmentCountPerFloor()}");
            Console.WriteLine();

            Console.WriteLine("Работа со свойствами");
            Console.WriteLine($"Высота до изменения: {building.Height} м");
            building.Height = 50.0;
            Console.WriteLine($"Высота после изменения: {building.Height} м");
            Console.WriteLine($"Новая высота этажа: {building.GetFloorHeight():F2} м");
            Console.WriteLine();
            //ДЗ 14.1
            Console.WriteLine("Информация о разработчике");
            Type buildingType = typeof(BuildingSeven);
            var attributes = buildingType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            foreach (DeveloperInfoAttribute attr in attributes)
            {
                Console.WriteLine($"Разработчик: {attr.DeveloperName}");
            }
            //Упр 14.1
            BankAccount accountt = new BankAccount(1000m, AccountType.Saving);
            account.HolderName = "Волкова Е.А.";
            account.Deposit(500m);
            account.Withdraw(200m);
            account.Deposit(300m);
            account.DumpToScreen();
        }
    }
}