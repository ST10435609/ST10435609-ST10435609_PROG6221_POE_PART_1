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
            // Start chatbot logic
            ChatBot bot = new ChatBot();
            bot.Start();


        }
    }
}
