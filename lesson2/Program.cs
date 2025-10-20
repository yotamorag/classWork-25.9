namespace lesson2
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("enter account number");
                int accountNumber = int.Parse(Console.ReadLine());
                Console.WriteLine("enter initial balance");
                int amount = int.Parse(Console.ReadLine());
                bankAccount account = new bankAccount(accountNumber, amount);

            }
            catch (FormatException ex)
            {
                Console.WriteLine("input was not in correct format" + ex.Message);
            }
            catch (AbandonedMutexException ex)
            {
                Console.WriteLine("An error occured while creating this account" + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(" unexpected error occured"+ ex.Message);
            }
        }
    }
}
