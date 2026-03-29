using System;
using System.Drawing;
using System.IO;


namespace CyberSecurityChatBot
{
    public class Logo
    {
        //constructor
        public Logo()
        {
            string path_project = AppDomain.CurrentDomain.BaseDirectory;

            //replace the bin\\Debug\\
            string new_path_project = path_project.Replace("bin\\Debug\\", "");

            //combine the new path with the image name

            string full_path = Path.Combine(new_path_project, "logo2.jpg");

            //display the image with the Ascii

            Bitmap image = new Bitmap(full_path);

            image = new Bitmap(image, new Size(70, 20));

            //  for loop, for inner and outer
            //nested

            for (int height = 0; height < image.Height; height++)
            {
                for (int width = 0; width < image.Width; width++)
                {
                    // get the pixel color
                    Color pixelColor = image.GetPixel(width, height);

                    int color = (pixelColor.R + pixelColor.G + pixelColor.B) / 3;

                    // make use of the char

                    char ascii_design = color > 200 ? ' ' : color > 150 ? '.' : color > 100 ? '*' : color > 50 ? '#' : '@';

                    //display the ascii design

                    Console.Write(ascii_design);

                }//end of the inner for loop

                Console.WriteLine();

            }//end of the outer for loop

            Console.WriteLine("\nWelcome to the Cybersecurity Awareness Bot!\n");
            Console.WriteLine("How can I assist you today?");
        }



    }// end of the class
}
