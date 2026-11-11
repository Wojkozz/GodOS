using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GodOS.System
{
    public static class WriteMessage
    {
        public static void BootMessage()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            int sleep_time = 50;

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Booting GodOS {Kernel.Version}");
                Console.Write(" | ");
                Thread.Sleep(sleep_time);
                Console.Clear();

                Console.Write($"Booting GodOS {Kernel.Version}");
                Console.Write(" / ");
                Thread.Sleep(sleep_time);
                Console.Clear();

                Console.Write($"Booting GodOS {Kernel.Version}");
                Console.Write(" - ");
                Thread.Sleep(sleep_time);
                Console.Clear();

                Console.Write($"Booting GodOS {Kernel.Version}");
                Console.Write(@" \ ");
                Thread.Sleep(sleep_time);
                Console.Clear();
            }
            Thread.Sleep(1000);

            Console.WriteLine(Kernel.Ascii_Logo);
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void WriteError(string error)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("[Error] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(error);
            
        }
        public static void WriteWarning(string warning)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("[Warning] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(warning);
        }
        public static void WriteInfo(string info)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("[Info] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(info);
        }
        public static void WriteOk(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("[Ok] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(message);
        }
        public static string CenterText(string text)
        {
            int consoleWidth = 90;
            int padding = (consoleWidth - text.Length) / 2;
            string centeredText = text.PadLeft(padding + text.Length).PadRight(consoleWidth);
            return centeredText;
        }
    }
}
