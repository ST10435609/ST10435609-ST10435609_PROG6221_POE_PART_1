using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
namespace CyberSecurityChatBot
{

    // import the system.media

    public class greetingWavSound
    {
        //constructor
        public greetingWavSound()
        {

            Console.WriteLine("=== Sound Player App ===");



            Console.WriteLine("\nSound is playing...");



            // get the current directory
            string project_location = AppDomain.CurrentDomain.BaseDirectory;

            // check if the file exists
            Console.WriteLine(project_location);

            //replace the bin\Debug\ to get the wav file name
            string updated_path = project_location.Replace("bin\\Debug\\", "");

            //combine the path with the wav file name

            string full_path = System.IO.Path.Combine(updated_path, "greeting.wav");
            //play the sound
            PlayGreeting(full_path);

        }//end of constructor


        // method to play the sound
        private void PlayGreeting(string full_path)
        {
            //try and catch block to handle any exceptions
            try
            {
                //play the sound
                using (SoundPlayer player = new SoundPlayer(full_path))
                {
                    //play sound till ending
                    player.PlaySync();
                }//end of using block

            }//end of try block

            catch (Exception error)
            {
                //show the error message
                Console.WriteLine("Error: " + error.Message);

            }//end of try and catch block

        }//end of method

    }//end of class
}
