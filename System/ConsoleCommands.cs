using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace GodOS.System
{
    public static class ConsoleCommands
    {
        public static void RunCommand(string commands)
        {
            string[] words = commands.Split(' ');
            if (words.Length > 0)
            {



                if (words[0] == "help")
                {
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine(WriteMessage.CenterText("Avaible Commands:"));
                    Console.WriteLine(WriteMessage.CenterText("help - displays available commands"));
                    Console.WriteLine(WriteMessage.CenterText("info - displays information"));
                    Console.WriteLine(WriteMessage.CenterText("version - display version"));
                    Console.WriteLine(WriteMessage.CenterText("clear - clears the screen"));
                    Console.WriteLine(WriteMessage.CenterText("diskspace - displays available disk space"));
                    Console.WriteLine(WriteMessage.CenterText("diskformat - formats the disk"));
                    Console.WriteLine(WriteMessage.CenterText("echo - creates text file [echo {text}>{file name with the extension}]"));
                    Console.WriteLine(WriteMessage.CenterText("openfile - opens a file [openfile file.txt]"));
                    Console.WriteLine(WriteMessage.CenterText("dir - displays the contents of the current directory"));
                    Console.WriteLine(WriteMessage.CenterText("exit - exits the operating system"));
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (words[0] == "diskformat")
                {
                    if (Kernel.fs.Disks[0].Partitions.Count > 0)
                    {
                        Kernel.fs.Disks[0].DeletePartition(0);
                    }
                    Kernel.fs.Disks[0].Clear();
                    Kernel.fs.Disks[0].CreatePartition((int)(Kernel.fs.Disks[0].Size / (1024 * 1024)));
                    Kernel.fs.Disks[0].FormatPartition(0, "FAT32", true);
                    WriteMessage.WriteOk("Success!");
                    WriteMessage.WriteWarning("GodOS will reboot in 5 seconds");
                    Thread.Sleep(5000);
                    Cosmos.System.Power.Reboot();
                }
                else if (words[0] == "diskspace")
                {
                    long free = Kernel.fs.GetAvailableFreeSpace(Kernel.Path);
                    WriteMessage.WriteInfo("Available disk space: " + free / 1024 + "KB");
                }
                else if (words[0] == "info")
                {
                    Console.WriteLine(WriteMessage.CenterText("GodOS"));
                    Console.WriteLine(WriteMessage.CenterText($"Version - {Kernel.Version}"));
                }
                else if (words[0] == "version")
                {
                    WriteMessage.WriteInfo($"GodOS version: {Kernel.Version}");
                }
                else if (words[0] == "clear")
                {
                    Console.Clear();
                }
                else if (words[0] == "dir")
                {
                    var Directories = Directory.GetDirectories(Kernel.Path);
                    var Files = Directory.GetFiles(Kernel.Path);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Directories (" + Directories.Length + ")");
                    Console.ForegroundColor = ConsoleColor.Gray;
                    for (int i = 0; i < Directories.Length; i++)
                    {
                        Console.WriteLine(Directories[i]);
                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Files (" + Files.Length + ")");
                    Console.ForegroundColor = ConsoleColor.Gray;
                    for (int i = 0; i < Files.Length; i++)
                    {
                        Console.WriteLine(Files[i]);
                    }
                }
                else if (words[0] == "echo")
                {
                    if (words.Length > 1)
                    {
                        string wholestring = "";

                        for (int i = 1; i < words.Length; i++)
                        {
                            wholestring += words[i] + " ";
                        }
                        int pathindex = wholestring.LastIndexOf(">");
                        string text = wholestring.Substring(0, pathindex);
                        string path = wholestring.Substring(pathindex + 1);
                        if (!path.Contains(@"\"))
                        {
                            path = Kernel.Path + path;
                        }
                        if (path.EndsWith(" "))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }
                        var file_stream = File.Create(path);
                        file_stream.Close();
                        File.WriteAllText(path, text);
                    }
                    else
                    {
                        WriteMessage.WriteError("No arguments provided! (helping command -> help)");
                    }
                }
                else if (words[0] == "openfile")
                {
                    if (words.Length > 1)
                    {
                        string path = words[1];
                        if (!path.Contains(@"\"))
                        {
                            path = Kernel.Path + path;
                        }
                        if (path.EndsWith(" "))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }
                        if (File.Exists(path))
                        {
                            string text = File.ReadAllText(path);

                            Console.Clear();
                            Console.BackgroundColor = ConsoleColor.Gray;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.WriteLine(WriteMessage.CenterText("Text Editor - Bajkal"));

                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.WriteLine(text);
                        }
                        else
                        {
                            WriteMessage.WriteError("File Doesn't exist!");
                        }
                    }
                }
                else if (words[0] == "exit")
                {
                    WriteMessage.WriteWarning("Are you sure you want to exit? (y/n)");
                    string areusure = Console.ReadLine();
                    if (areusure == "y")
                    {
                        WriteMessage.WriteWarning("GodOS will shutdown in 5 seconds");
                        Thread.Sleep(5000);
                        Cosmos.System.Power.Shutdown();
                    }
                    else if (areusure == "n")
                    {
                        WriteMessage.WriteInfo("Exit canceled.");
                    }
                    else
                    {
                        WriteMessage.WriteError("Invalid input! (y/n)");
                    }



                }
                else
                {
                    WriteMessage.WriteError("Type some command pls! (helping command -> help)");
                }
            }
        }
    }
}
