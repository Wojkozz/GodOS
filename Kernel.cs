using System;
using System.Threading;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.Kernel.System;
using GodOS.System;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Storage;

namespace GodOS
{
    public class Kernel : Sys.Kernel
    {
        int consoleWidth = 80;
        int consoleHeight = 80;
        public static string Ascii_Logo = "  /$$$$$$                  /$$  /$$$$$$   /$$$$$$ \r\n /$$__  $$                | $$ /$$__  $$ /$$__  $$\r\n| $$  \\__/  /$$$$$$   /$$$$$$$| $$  \\ $$| $$  \\__/\r\n| $$ /$$$$ /$$__  $$ /$$__  $$| $$  | $$|  $$$$$$ \r\n| $$|_  $$| $$  \\ $$| $$  | $$| $$  | $$ \\____  $$\r\n| $$  \\ $$| $$  | $$| $$  | $$| $$  | $$ /$$  \\ $$\r\n|  $$$$$$/|  $$$$$$/|  $$$$$$$|  $$$$$$/|  $$$$$$/\r\n \\______/  \\______/  \\_______/ \\______/  \\______/ \r\n                                                  \r\n                                                  \r\n                                                  ";
        public static string Version = "0.0.3-2";

        // Gen3 uzywa sciezek w stylu Unix zamiast "0:\"
        public const string MountPoint = "/mnt";
        public static string Path = MountPoint + "/";
        public static bool Mounted = false;

        protected override void BeforeRun()
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("[GodOS] ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("start");
                WriteMessage.BootMessage();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("[GodOS] ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("boot message ok");
                MountDisk();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("[GodOS] ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("mount ok");
            }
            catch (Exception e) {


            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[GodOS] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("BeforeRun failed: " + e);
            }
        }


        public static bool MountDisk()
        {
            // zwraca false, jesli nazwa jest juz zajeta - to nie jest blad
            VfsManager.RegisterFileSystem("fat", new FatFileSystemType());

            if (StorageManager.Partitions.Count == 0)
            {
                WriteMessage.WriteWarning("No partitions found. Type 'diskformat' to prepare the disk.");
                return false;
            }

            if (VfsManager.TryMount("fat", StorageManager.Partitions[0], MountFlags.None, MountPoint, out _))
            {
                WriteMessage.WriteOk("Disk mounted at " + MountPoint);
                Mounted = true;
                return true;
            }

            WriteMessage.WriteWarning("No FAT volume found. Type 'diskformat' to prepare the disk.");
            return false;
        }

        protected override void Run()
        {
            Console.Write(Path + ">");
            string command = Console.ReadLine() ?? "";
            try
            {
                ConsoleCommands.RunCommand(command);
            }
            catch (Exception e)
            {
                WriteMessage.WriteError(e.Message);
            }
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
