namespace lesson2
{
    internal class bankAccount
    {
        public int AccountId { get; init; }
        public int Balance { get; private set; }


        public bankAccount(int accountId, int initialBalance)
        {
            if (accountId <= 0)
            {
                throw new ArgumentOutOfRangeException("Account ID must be positive");
            }
            AccountId = accountId;
            if (accountId < 0)
            {
                throw new ArgumentOutOfRangeException("initial balance cannot be negative");
            }
            Balance = initialBalance;
        }

        public bool Withdraw(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("withdraw amount cannot be negative");
            }

            if (amount > Balance )
            {
                return false;
            }
            else
            {
                Balance -= amount;
                return true;
            }
        }

        public void Deposit(int amount) 
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("deposit amount cannot be negative");
            }
            Balance += amount; 
        }
    }
}



