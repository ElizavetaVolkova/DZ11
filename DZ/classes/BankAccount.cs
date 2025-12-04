using DZ.enums;
namespace DZ.classes
{
    public class BankAccount
    {
        private string accNumber;
        private decimal accBalance;
        private AccountType accType;
        private static int accountCounter = 0;
        private List<BankTransaction> transactions = new List<BankTransaction>();
        private string holderName;
        internal BankAccount() : this(string.Empty, 0m, AccountType.Current) { }
        internal BankAccount(decimal balance) : this(string.Empty, balance, AccountType.Current) { }
        internal BankAccount(AccountType accountType) : this(string.Empty, 0m, accountType) { }
        internal BankAccount(decimal balance, AccountType accountType) : this(string.Empty, balance, accountType) { }
        internal BankAccount(string accountNumber, decimal balance, AccountType accountType)
        {
            accNumber = string.IsNullOrEmpty(accountNumber) ? GenerateAccountNumber() : accountNumber;
            accBalance = balance;
            accType = accountType;

            if (accBalance > 0)
                AddTransaction(accBalance);
        }
        public BankTransaction this[int index]
        {
            get
            {
                if (index >= 0 && index < transactions.Count)
                    return transactions[index];
                throw new IndexOutOfRangeException("Индекс вне диапазона!");
            }
        }
        public string AccountNumber => accNumber;
        public AccountType AccountType => accType;
        public decimal Balance => accBalance;
        public string HolderName
        {
            get => holderName;
            set => holderName = value;
        }
        private void AddTransaction(decimal amount)
        {
            var transaction = new BankTransaction(amount);
            transactions.Add(transaction);
        }
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= accBalance)
            {
                accBalance -= amount;
                AddTransaction(-amount);
                Console.WriteLine($"Со счета списано {amount}. Новый баланс: {accBalance}");
                return true;
            }
            else
            {
                Console.WriteLine($"Недостаточно средств на счете для снятия. Текущий баланс: {accBalance}");
                return false;
            }
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                accBalance += amount;
                AddTransaction(amount);
                Console.WriteLine($"Пополнение счета на сумму {amount}. Новый баланс: {accBalance}");
            }
            else
            {
                Console.WriteLine("Сумма перевода должна быть положительной");
            }
        }
        public static bool Transfer(BankAccount fromAccount, BankAccount toAccount, decimal amount)
        {
            if (fromAccount == null || toAccount == null)
            {
                Console.WriteLine("Ошибка: один из счетов не существует");
                return false;
            }
            if (amount <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть положительной");
                return false;
            }
            if (fromAccount.Withdraw(amount)) 
            {
                toAccount.Deposit(amount); 
                Console.WriteLine($"Перевод выполнен! Сумма {amount} была переведена со счёта {fromAccount.AccountNumber} на счёт {toAccount.AccountNumber}");
                return true;
            }
            else
            {
                Console.WriteLine($"Недостаточно средств на счёте {fromAccount.AccountNumber}");
                return false;
            }
        }
        private string GenerateAccountNumber()
        {
            accountCounter++;
            return $"Номер счёта: {accountCounter}";
        }
        public void PrintAccountInfo()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О БАНКОВСКОМ СЧЕТЕ ===");
            Console.WriteLine($"Номер счёта: {AccountNumber}");
            Console.WriteLine($"Имя владельца: {HolderName}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Тип счёта: {AccountType}");
            Console.WriteLine($"Всего транзакций: {transactions.Count}");
        }
        public void DumpToScreen()
        {
            Console.WriteLine("DUMP TO SCREEN");
            Console.WriteLine($"Номер счёта: {AccountNumber}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Тип счёта: {AccountType}");
            Console.WriteLine($"Общее количество транзакций: {transactions.Count}");
            foreach (var transaction in transactions)
            {
                Console.WriteLine($"{transaction.TransactionDate}: сумма {transaction.Amount}");
            }
        }
    }
}
