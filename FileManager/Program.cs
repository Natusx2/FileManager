using System;
using System.IO;

class Program
{
    static void Main()
    {
        string currentPath = Directory.GetCurrentDirectory();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Current path: " + currentPath);
            Console.WriteLine();

            string[] dirs = Directory.GetDirectories(currentPath);
            string[] files = Directory.GetFiles(currentPath);

            Console.WriteLine("Folders:");
            for (int i = 0; i < dirs.Length; i++)
                Console.WriteLine($"[D] {i}: {Path.GetFileName(dirs[i])}");

            Console.WriteLine();
            Console.WriteLine("Files:");
            for (int i = 0; i < files.Length; i++)
                Console.WriteLine($"[F] {i}: {Path.GetFileName(files[i])}");

            Console.WriteLine();
            Console.WriteLine("Commands:");
            Console.WriteLine("cd <index> - open folder");
            Console.WriteLine("back - go back");
            Console.WriteLine("open <index> - open file");
            Console.WriteLine("del f <index> - delete file");
            Console.WriteLine("del d <index> - delete folder");
            Console.WriteLine("exit");

            Console.Write("\nEnter command: ");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');

            try
            {
                if (parts[0] == "cd")
                {
                    int index = int.Parse(parts[1]);
                    currentPath = dirs[index];
                }
                else if (parts[0] == "back")
                {
                    DirectoryInfo parent = Directory.GetParent(currentPath);
                    if (parent != null)
                        currentPath = parent.FullName;
                }
                else if (parts[0] == "open")
                {
                    int index = int.Parse(parts[1]);
                    string content = File.ReadAllText(files[index]);
                    Console.Clear();
                    Console.WriteLine(content);
                    Console.WriteLine("\nPress any key...");
                    Console.ReadKey();
                }
                else if (parts[0] == "del")
                {
                    if (parts[1] == "f")
                    {
                        int index = int.Parse(parts[2]);
                        File.Delete(files[index]);
                    }
                    else if (parts[1] == "d")
                    {
                        int index = int.Parse(parts[2]);
                        Directory.Delete(dirs[index], true);
                    }
                }
                else if (parts[0] == "exit")
                {
                    break;
                }
            }
            catch
            {
                Console.WriteLine("Error");
                Console.ReadKey();
            }
        }
    }
}