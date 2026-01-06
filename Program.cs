using System;
using System.IO;
using System.Threading;

class Program
{
    static int txtCount = 0;
    static int mp3Count = 0;
    static int jpgCount = 0;

    static void Main()
    {
        string path = @"C:\YourFolder";

        Thread t1 = new Thread(() => SearchFiles(path, ".txt", ref txtCount));
        Thread t2 = new Thread(() => SearchFiles(path, ".mp3", ref mp3Count));
        Thread t3 = new Thread(() => SearchFiles(path, ".jpg", ref jpgCount));

        t1.Start();
        t2.Start();
        t3.Start();

        t1.Join();
        t2.Join();
        t3.Join();

        Console.WriteLine("\nSearch finished!");
        Console.WriteLine("TXT files found: " + txtCount);
        Console.WriteLine("MP3 files found: " + mp3Count);
        Console.WriteLine("JPG files found: " + jpgCount);

        Console.ReadKey();
    }

    static void SearchFiles(string path, string extension, ref int count)
    {
        try
        {
            string[] files = Directory.GetFiles(path, "*" + extension, SearchOption.AllDirectories);
            foreach (var file in files)
            {
                count++;
                Console.WriteLine(extension + " found: " + file);
            }
        }
        catch
        {
        }
    }
}