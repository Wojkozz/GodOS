using System;
using System.Threading;

namespace GodOS.System
{
    public static class WriteMessage
    {
        private const int ConsoleWidth = 80;

        public static void BootMessage()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            string[] frames = { "|", "/", "-", "\\" };
            for (int i = 0; i < 3; i++)
            {
                foreach (string frame in frames)
                {
                    Console.Write($"Booting GodOS {Kernel.Version} {frame} ");
                    Thread.Sleep(50);
                    Console.Clear();
                }
            }
            Thread.Sleep(1000);

            Console.WriteLine(Kernel.Ascii_Logo);
            Console.ForegroundColor = ConsoleColor.White;
        }

        private static void Write(string tag, ConsoleColor color, string message)
        {
            Console.ForegroundColor = color;
            Console.Write($"[{tag}] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(message);
        }

        public static void WriteError(string error) => Write("Error", ConsoleColor.Red, error);
        public static void WriteWarning(string warning) => Write("Warning", ConsoleColor.Yellow, warning);
        public static void WriteInfo(string info) => Write("Info", ConsoleColor.Cyan, info);
        public static void WriteOk(string message) => Write("Ok", ConsoleColor.Green, message);

        public static string CenterText(string text)
        {
            int padding = (ConsoleWidth - text.Length) / 2;
            return text.PadLeft(padding + text.Length).PadRight(ConsoleWidth);
        }
    }
}