using System;
using System.Threading;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.System;
using GodOS.System;
using Cosmos.System.FileSystem;

namespace GodOS
{
    public class Kernel : Sys.Kernel
    {
        public static string Ascii_Logo = "  /$$$$$$                  /$$  /$$$$$$   /$$$$$$ \r\n /$$__  $$                | $$ /$$__  $$ /$$__  $$\r\n| $$  \\__/  /$$$$$$   /$$$$$$$| $$  \\ $$| $$  \\__/\r\n| $$ /$$$$ /$$__  $$ /$$__  $$| $$  | $$|  $$$$$$ \r\n| $$|_  $$| $$  \\ $$| $$  | $$| $$  | $$ \\____  $$\r\n| $$  \\ $$| $$  | $$| $$  | $$| $$  | $$ /$$  \\ $$\r\n|  $$$$$$/|  $$$$$$/|  $$$$$$$|  $$$$$$/|  $$$$$$/\r\n \\______/  \\______/  \\_______/ \\______/  \\______/ \r\n                                                  \r\n                                                  \r\n                                                  ";
        public static string Version = "0.0.2";
        public static string Path = @"0:\";
        public static CosmosVFS fs;
        protected override void BeforeRun()
        {
            Console.SetWindowSize(90, 30);
            Console.OutputEncoding = Cosmos.System.ExtendedASCII.CosmosEncodingProvider.Instance.GetEncoding(437);
            fs = new Cosmos.System.FileSystem.CosmosVFS();
            Cosmos.System.FileSystem.VFS.VFSManager.RegisterVFS(fs);
            WriteMessage.BootMessage();
            
        }

        protected override void Run()
        {
            Console.Write(Path + ">");
            var command = Console.ReadLine();
            ConsoleCommands.RunCommand(command);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
