namespace DZ.classes
{
    public class BankTransaction
    {
        public DateTime TransactionDate { get; }
        public decimal Amount { get; }
        public BankTransaction(decimal amount)
        {
            TransactionDate = DateTime.Now;
            Amount = amount;
        }
        public override string ToString()
        {
            return $"{TransactionDate} - {Amount:C}";
        }
    }
}
