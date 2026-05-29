using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem.UI
{
    public static class ConsoleHelper
    {
        // TITLE
        public static void PrintTitle(
            string title)
        {
            Console.ForegroundColor =
                ConsoleColor.Cyan;

            Console.WriteLine(
                "\n================================================");

            Console.WriteLine(
                $"           {title.ToUpper()}");

            Console.WriteLine(
                "================================================\n");

            Console.ResetColor();
        }

        // SUCCESS MESSAGE
        public static void PrintSuccess(
            string message)
        {
            Console.ForegroundColor =
                ConsoleColor.Green;

            Console.WriteLine(
                $"\n[SUCCESS] {message}");

            Console.ResetColor();
        }

        // ERROR MESSAGE
        public static void PrintError(
            string message)
        {
            Console.ForegroundColor =
                ConsoleColor.Red;

            Console.WriteLine(
                $"\n[ERROR] {message}");

            Console.ResetColor();
        }

        // WARNING MESSAGE
        public static void PrintWarning(
            string message)
        {
            Console.ForegroundColor =
                ConsoleColor.Yellow;

            Console.WriteLine(
                $"\n[WARNING] {message}");

            Console.ResetColor();
        }

        // LINE
        public static void DrawLine()
        {
            Console.WriteLine(
                "------------------------------------------------");
        }

        // STRING INPUT
        public static string GetStringInput(
            string message)
        {
            Console.Write(message);

            return Console.ReadLine();
        }

        // INTEGER INPUT
        public static int GetIntInput(
            string message)
        {
            int value;

            Console.Write(message);

            while (!int.TryParse(
                Console.ReadLine(),
                out value))
            {
                PrintError(
                    "Invalid Number.");

                Console.Write(message);
            }

            return value;
        }

        // YES NO
        public static bool GetYesNo(
            string message)
        {
            while (true)
            {
                Console.Write(
                    $"{message} (Y/N): ");

                string input =
                    Console.ReadLine()
                    .ToUpper();

                if (input == "Y")
                {
                    return true;
                }

                else if (input == "N")
                {
                    return false;
                }

                else
                {
                    PrintError(
                        "Enter Y or N only.");
                }
            }
        }

        // PAUSE
        public static void Pause()
        {
            Console.ForegroundColor =
                ConsoleColor.DarkGray;

            Console.WriteLine(
                "\nPress any key to continue...");

            Console.ResetColor();

            Console.ReadKey();
        }

        // CLEAR SCREEN
        public static void Clear()
        {
            Console.Clear();
        }
    }
}
