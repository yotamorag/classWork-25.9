using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myDictionary
{
    internal class user
    {
        public String userName { get; set; }
        public List<string> Friends { get; private set; }
        public user(String username) { this.userName = username; List<string> Friends = new List<string>(); }
        public bool AddFriend(string friendName)
        {
            bool exist;
            for (int i = 0; i < Friends.Count; i++)
            {
                if (Friends[i] == friendName)
                {
                    exist = true; break;
                }
                else { exist = false; }
            }
            if (!exist && userName != null)
            {
                Friends.Add(userName);
                Console.WriteLine("user added successfully");
            }
            return exist;
        }

        public bool RemoveFriend(string friendName)
        {
            bool exist;
            for (int i = 0; i < Friends.Count; i++)
            {
                if (Friends[i] == friendName)
                {
                    exist = true; break;
                }
                else { exist = false; }
            }
            if (exist)
            {
                Friends.Remove(userName);
                Console.WriteLine("user removed successfully");
                return exist;
            }
            else { return false; }

        }
        public void PrintFriends()
        {
            Console.WriteLine("{this.Username}'s Friends");
            for (int i = 0; ; i++)
            {
                Console.WriteLine(Friends[i]);
            }
        }
        public Dictionary<string, List<string>> GetFriendsOfFriends(Dictionary<string, user> network)
        {
            Dictionary<string, List<string>> friendsOf = new Dictionary<string, List<string>>();
            foreach (var item in Friends)
            {
                if (network.TryGetValue(item, out user value))
                {
                    friendsOf.Add(value.userName, value.Friends);
                }

            }
            return friendsOf;

        }




    }
}
}
