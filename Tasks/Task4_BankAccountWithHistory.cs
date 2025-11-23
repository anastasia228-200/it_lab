namespace Tasks;

public class Transaction
{
    public DateTime Timestamp { get; }
    public decimal Amount { get; }
    public string Type { get; }

    public Transaction(DateTime timestamp, decimal amount, string type)
    {
        Timestamp = timestamp;
        Amount = amount;
        Type = type;
    }
}

public class BankAccountWithHistory
{
    private decimal balance;
    private readonly List<Transaction> history = new List<Transaction>();

    public decimal Balance => balance;
    public IReadOnlyList<Transaction> History => history.AsReadOnly();

    public BankAccountWithHistory(decimal initialBalance)
    {
        /* TODO:
        * 1. Если initialBalance < 0 — бросить ArgumentException.
        * 2. Инициализировать balance и history = new List<Transaction>().
        * 3. Добавить в history начальную транзакцию с типом "Deposit" и суммой initialBalance (Timestamp — сейчас).
        */

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative", nameof(initialBalance));

        balance = initialBalance;
        history = new List<Transaction>();

        //добавляем начальную транзакцию как депозит
        if (initialBalance > 0)
        {
            history.Add(new Transaction(DateTime.Now, initialBalance, "Deposit"));
        }
    }

    public void Deposit(decimal amount)
    {
        /* TODO:
        * 1. Если amount <= 0 — ArgumentException.
        * 2. Увеличить balance, добавить Transaction с текущим временем, type="Deposit".
        */

        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive", nameof(amount));

        balance += amount;
        history.Add(new Transaction(DateTime.Now, amount, "Deposit"));
    }

    public void Withdraw(decimal amount)
    {
        /* TODO:
        * 1. Если amount <= 0 — ArgumentException.
        * 2. Если amount > balance — InvalidOperationException.
        * 3. Уменьшить balance, добавить Transaction с текущим временем, type="Withdraw".
        */

        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive", nameof(amount));

        if (amount > balance)
            throw new InvalidOperationException("Insufficient funds for withdrawal");

        balance -= amount;
        history.Add(new Transaction(DateTime.Now, amount, "Withdraw"));
    }

    public decimal SumDepositsByDate(DateTime date)
    {
        /* TODO:
        * 1. Использовать LINQ (Where+Sum): найти транзакции типа "Deposit", у которых Timestamp.Date == date.Date.
        * 2. Вернуть сумму их Amount. Если нет — вернуть 0.
        */

        return history
            .Where(t => t.Type == "Deposit" && t.Timestamp.Date == date.Date)
            .Sum(t => t.Amount);
    }
}