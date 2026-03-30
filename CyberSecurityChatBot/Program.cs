using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityChatBot
{
    public class Program
    {
        static void Main(string[] args)
        {

            // 1. Show ASCII Logo
            new Logo();

            // 2. Play Sound
            new greetingWavSound();

            // 3. Welcome Message
            Console.WriteLine("\nWelcome to the Cybersecurity Awareness Bot!\n");
            Console.WriteLine("How can I assist you today?\n");

        }
    }
}
