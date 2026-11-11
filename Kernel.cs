using System;
using System.Threading;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.System;

namespace GodOS
{
    public class Kernel : Sys.Kernel
    {
        public string ascii_logo = "  /$$$$$$                  /$$  /$$$$$$   /$$$$$$ \r\n /$$__  $$                | $$ /$$__  $$ /$$__  $$\r\n| $$  \\__/  /$$$$$$   /$$$$$$$| $$  \\ $$| $$  \\__/\r\n| $$ /$$$$ /$$__  $$ /$$__  $$| $$  | $$|  $$$$$$ \r\n| $$|_  $$| $$  \\ $$| $$  | $$| $$  | $$ \\____  $$\r\n| $$  \\ $$| $$  | $$| $$  | $$| $$  | $$ /$$  \\ $$\r\n|  $$$$$$/|  $$$$$$/|  $$$$$$$|  $$$$$$/|  $$$$$$/\r\n \\______/  \\______/  \\_______/ \\______/  \\______/ \r\n                                                  \r\n                                                  \r\n                                                  ";
        public string version = "beta - 0.0.1";
        protected override void BeforeRun()
        {
            Console.SetWindowSize(90, 30);
            Console.OutputEncoding = Cosmos.System.ExtendedASCII.CosmosEncodingProvider.Instance.GetEncoding(437);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(ascii_logo);
        }

        protected override void Run()
        {
            Console.WriteLine("Hello World!");
            Thread.Sleep(1000);
        }
    }
}
