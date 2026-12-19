using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Sys = Cosmos.Kernel.System;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Storage;

namespace GodOS.System
{
    public static class ConsoleCommands
    {
        // "text.txt" -> "/mnt/text.txt", "/mnt/dir/text.txt" zostaje bez zmian
        private static string ResolvePath(string path)
        {
            path = path.Trim();
            if (!path.StartsWith("/"))
            {
                path = Kernel.Path + path;
            }
            return path;
        }

        private static bool RequireMount()
        {
            if (!Kernel.Mounted)
            {
                WriteMessage.WriteError("Disk is not mounted! Use 'diskformat' first.");
                return false;
            }
            return true;
        }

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
                    IBlockDevice? disk = null;
                    foreach (IBlockDevice device in StorageManager.Devices)
                    {
                        if (!device.Name.StartsWith("cdrom"))
                        {
                            disk = device;
                            break;
                        }
                    }
                    if (disk == null)
                    {
                        WriteMessage.WriteError("No writable disk found! Run with: cosmos run --disk disk.img");
                        return;
                    }

                    // >>> NOWE: potwierdzenie przed skasowaniem dysku <<<
                    ulong sizeMb = disk.BlockCount * disk.BlockSize / (1024 * 1024);
                    WriteMessage.WriteWarning($"This will ERASE {disk.Name} ({sizeMb} MB). Type the disk name to confirm:");
                    if ((Console.ReadLine() ?? "") != disk.Name)
                    {
                        WriteMessage.WriteInfo("Canceled.");
                        return;
                    }
                    // >>> KONIEC NOWEGO <<<

                    // zwraca false, jesli nic nie jest zamontowane - ignorujemy
                    VfsManager.TryUnmount(Kernel.MountPoint);
                    Kernel.Mounted = false;

                    // nowa tablica partycji + jedna partycja na caly dysk (z zapasem na koncu dla GPT)
                    Gpt.Create(disk);
                    ulong start = 2048;
                    ulong count = disk.BlockCount - start - 2048;
                    if (!PartitionManager.Create(disk, startSector: start, sectorCount: count,
                                                 mbrSystemId: 0x0C, gptType: Gpt.BasicDataPartitionType))
                    {
                        WriteMessage.WriteError("Creating partition failed!");
                        return;
                    }
                    StorageManager.RescanPartitions(disk);

                    var partitions = StorageManager.GetPartitions(disk);
                    if (partitions.Count == 0)
                    {
                        WriteMessage.WriteError("Partition not found after rescan!");
                        return;
                    }

                    FatFormatOptions options = new()
                    {
                        Type = FatType.Fat32,
                        VolumeLabel = "GODOS      ",
                    };
                    if (!VfsManager.TryFormat("fat", partitions[0], options))
                    {
                        WriteMessage.WriteError("Format failed!");
                        return;
                    }

                    WriteMessage.WriteOk("Success!");
                    WriteMessage.WriteWarning("GodOS will reboot in 5 seconds");
                    Thread.Sleep(5000);
                    Sys.Power.Reboot();
                }
                else if (words[0] == "diskspace")
                {
                    if (!RequireMount()) return;

                    if (VfsManager.TryStatFs(Kernel.MountPoint, out VfsStatFs stats))
                    {
                        ulong free = stats.AvailableBlocks * stats.BlockSize;
                        WriteMessage.WriteInfo("Available disk space: " + free / 1024 + "KB");
                    }
                    else
                    {
                        WriteMessage.WriteError("Cannot read disk space!");
                    }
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
                    if (!RequireMount()) return;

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
                    if (!RequireMount()) return;

                    if (words.Length > 1)
                    {
                        string wholestring = string.Join(" ", words, 1, words.Length - 1);
                        int pathindex = wholestring.LastIndexOf('>');
                        if (pathindex < 0)
                        {
                            WriteMessage.WriteError("Missing '>' ! Usage: echo {text}>{file}");
                            return;
                        }

                        string text = wholestring.Substring(0, pathindex).TrimEnd();
                        string fileName = wholestring.Substring(pathindex + 1).Trim();
                        if (fileName.Length == 0)
                        {
                            WriteMessage.WriteError("No file name provided!");
                            return;
                        }

                        // WriteAllText samo tworzy plik, File.Create nie jest potrzebne
                        File.WriteAllText(ResolvePath(fileName), text);
                    }
                    else
                    {
                        WriteMessage.WriteError("No arguments provided! (helping command -> help)");
                    }
                }
                else if (words[0] == "openfile")
                {
                    if (!RequireMount()) return;

                    if (words.Length > 1)
                    {
                        string path = ResolvePath(words[1]);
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
                    else
                    {
                        WriteMessage.WriteError("No file name provided! (openfile file.txt)");
                    }
                }
                else if (words[0] == "exit")
                {
                    WriteMessage.WriteWarning("Are you sure you want to exit? (y/n)");
                    string areusure = Console.ReadLine() ?? "";
                    if (areusure == "y")
                    {
                        WriteMessage.WriteWarning("GodOS will shutdown in 5 seconds");
                        Thread.Sleep(5000);
                        Sys.Power.Shutdown();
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
                else if (words[0] == "disks")
                {
                    foreach (IBlockDevice d in StorageManager.Devices)
                    {
                        WriteMessage.WriteInfo(d.Name + " - " + d.BlockCount * d.BlockSize / (1024 * 1024) + " MB");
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
