namespace Lesson_3
{
    internal class Program
    {
        string void Main(string[] args) {
            Warrior w1 = new Warrior("Yehonatan");
            Console.WriteLine(w1.Name);
            Warrior w2 = new Warrior("Yotam", 10);
            Warrior Wiz = new Warrior("Alon");
            Player[] players = new Player[3];
            players[0] = w1;
            players[1] = Wiz;
            players[2] = w2;
            for (int i = 0; i < players.Length; i++) {
                Console.WriteLine(players[i].Name+ "hp:" + players[i].HealingPoints);
                if (players[i] is Warrior W)
                {
                    Console.WriteLine(W.HasSword);
                }
                players[i] = w2;

            }

        }
    }
}
