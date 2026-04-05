using System;
using System.Threading;

namespace CyberSecurityChatBot
{
    public class ChatBot
    {

        // declare  variables 

        private string userName = "";
        private string userQuestion = "";

        public void Start()
        {
            // Entry point for the chatbot sequence. Show a welcome message,
            // ask for the user's name, and then begin the interactive chat loop.
            ShowWelcomeSection();
            AskUserName();
            StartChat();
        }

        private void ShowWelcomeSection()
        {
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================================");
            Console.WriteLine("              Cybersecurity Awareness Bot!                   ");
            Console.WriteLine("============================================================");
            Console.ResetColor();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("ChatBot: ");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            // Print the welcome message.
            TypeText("Welcome to the Cybersecurity Awareness Bot.");
            Console.ResetColor();

            Console.WriteLine();
        }

        private void AskUserName()
        {
            do
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("ChatBot: ");
                Console.ResetColor();


                Console.ForegroundColor = ConsoleColor.Cyan;
                TypeText("Please enter your name.");
                Console.ResetColor();

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.Write("You: ");
                Console.ResetColor();



                // Read the user's name from the console.
                // value is provided.
                userName = Console.ReadLine();

                Console.WriteLine();

                if (string.IsNullOrWhiteSpace(userName))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("ChatBot: ");
                    Console.ResetColor();
                    TypeText("I didn't catch your name. Please try again.");
                    Console.WriteLine();
                }

            } while (string.IsNullOrWhiteSpace(userName));

            // Trim whitespace from the captured name before using it.
            userName = userName.Trim();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("ChatBot: ");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            // Greet the user and prompt for their question topic.
            TypeText("Hi " + userName + ". How can I help you today?\n ***e.g (password safety,Phishing,Safe browsing)***");
            Console.ResetColor();

            Console.WriteLine();
        }

        private void StartChat()
        {
            do
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.Write(userName + ": ");
                Console.ResetColor();

                // Read the user's question/input. 
                userQuestion = Console.ReadLine();

                Console.WriteLine();

                if (string.IsNullOrWhiteSpace(userQuestion))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("ChatBot: ");
                    Console.ResetColor();
                    TypeText("Please type something so I can help.");
                    Console.WriteLine();
                    continue;
                }

                // makes the question to be matching case-insensitive,
                userQuestion = userQuestion.Trim().ToLower();
                Respond(userQuestion);

                Console.WriteLine();

            } while (userQuestion != "exit");
        }

        private void Respond(string question)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("ChatBot: ");
            Console.ResetColor();

            // The response answers
            if (question == "how are you" || question == "how are you?")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                TypeText("I'm doing well, thanks for asking. I'm ready to help.");
            }
            else if (question == "what's your purpose?" || question == "what's your purpose" || question == "what is your purpose")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                TypeText("My purpose is to help people learn how to stay safer online and understand basic cybersecurity.");
            }
            else if (question == "what can i ask you about?" || question == "what can i ask you about")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                TypeText("You can ask me about things like passwords, phishing, and safe browsing.");
            }
            else if (question.Contains("password"))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                TypeText("A strong password should be hard to guess and should include a mix of letters, numbers, and symbols. It's also a good idea not to use the same password everywhere.");
            }
            else if (question.Contains("phishing"))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                TypeText("Phishing is when someone tries to trick you into giving away personal information, usually through fake emails, messages, or websites that look real.");
            }
            else if (question.Contains("safe browsing") || question.Contains("browsing"))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                TypeText("Safe browsing means being careful about the websites you visit, avoiding suspicious links, and keeping your browser and antivirus up to date.");
            }
            else if (question == "exit")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                TypeText("Goodbye, " + userName + ". Thanks for chatting, and stay safe online.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                TypeText("I didn't quite understand that. Could you rephrase?");
            }

            Console.ResetColor();
        }

        private void TypeText(string message)
        {
            // Helper that prints text one character at a time to create a
            // typing effect.
            foreach (char letter in message)
            {
                Console.Write(letter);
                Thread.Sleep(20);
            }
            Console.WriteLine();
        }
    }//end of class
}// end of namespace