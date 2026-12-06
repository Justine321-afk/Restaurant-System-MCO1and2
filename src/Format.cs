using System;

namespace Format
{
    public class Message // The Validation Message
    {
        public void DisplayInGreen(string message) // A method that displays the message in green
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\n" + message);
            Console.ResetColor();
        }

        public void DisplayInRed(string message) // A method that displays the message in red
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("\n" + message);
            Console.ResetColor();
        }
    }

    public class System // The System Styling
    {
        public void Line() // Instead of hardcoding line breaks
        {
            Console.WriteLine(new string('-', 56));
        }

        public void Title(string title) // Custom-built for less code
        {
            int padding = (56 - title.Length) / 2;
            Console.WriteLine($"{new string(' ', padding)}{title}");
        }
        
        public void SubTitle(string subTitle) // With color
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"> {subTitle}");
            Console.ResetColor();
        }
    }
}
