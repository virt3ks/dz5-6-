using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;

class Program
{
    static Mutex mutex1 = new Mutex(false);
    static Mutex mutex2 = new Mutex(false);
    static Mutex mutex3 = new Mutex(false);

    static string numbersFile = "numbers.txt";
    static string primesFile = "primes.txt";
    static string primesEnding7File = "primes_ending_7.txt";
    static string reportFile = "report.txt";

    static void Main()
    {
        Thread t1 = new Thread(GenerateNumbers);
        Thread t2 = new Thread(FilterPrimes);
        Thread t3 = new Thread(FilterPrimesEnding7);
        Thread t4 = new Thread(GenerateReport);

        t1.Start();
        t2.Start();
        t3.Start();
        t4.Start();

        t1.Join();
        t2.Join();
        t3.Join();
        t4.Join();

        Console.WriteLine("Усі потоки завершили роботу.");
    }

    static void GenerateNumbers()
    {
        Console.WriteLine("Перший потік: Генерація чисел...");

        Random rnd = new Random();
        using (StreamWriter sw = new StreamWriter(numbersFile))
        {
            for (int i = 0; i < 100; i++)
            {
                int num = rnd.Next(1, 1000);
                sw.WriteLine(num);
            }
        }

        Console.WriteLine("Перший потік: Запис завершено.");

        mutex1.ReleaseMutex();
    }

    static void FilterPrimes()
    {
        mutex1.WaitOne();

        Console.WriteLine("Другий потік: Фільтрація простих чисел...");

        var primes = new List<int>();

        foreach (var line in File.ReadLines(numbersFile))
        {
            if (int.TryParse(line, out int num) && IsPrime(num))
                primes.Add(num);
        }

        using (StreamWriter sw = new StreamWriter(primesFile))
        {
            foreach (var p in primes)
                sw.WriteLine(p);
        }

        Console.WriteLine("Другий потік: Запис простих чисел завершено.");

        mutex2.ReleaseMutex();
    }

    static void FilterPrimesEnding7()
    {
        mutex2.WaitOne();

        Console.WriteLine("Третій потік: Фільтрація простих чисел, що закінчуються на 7...");

        var primesEnding7 = new List<int>();

        foreach (var line in File.ReadLines(primesFile))
        {
            if (int.TryParse(line, out int num))
            {
                if (num % 10 == 7 && IsPrime(num))
                    primesEnding7.Add(num);
            }
        }

        using (StreamWriter sw = new StreamWriter(primesEnding7File))
        {
            foreach (var p in primesEnding7)
                sw.WriteLine(p);
        }

        Console.WriteLine("Третій потік: Запис завершено.");

        mutex3.ReleaseMutex();
    }

    static void GenerateReport()
    {
        mutex3.WaitOne();

        Console.WriteLine("Четвертий потік: Генерація звіту...");

        var files = new[] { numbersFile, primesFile, primesEnding7File };

        using (StreamWriter sw = new StreamWriter(reportFile))
        {
            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file);
                long size = new FileInfo(file).Length;

                sw.WriteLine($"Файл: {file}");
                sw.WriteLine($"Кількість чисел: {lines.Length}");
                sw.WriteLine($"Розмір файлу (байт): {size}");
                sw.WriteLine("Вміст:");
                foreach (var line in lines)
                {
                    sw.WriteLine(line);
                }
                sw.WriteLine(new string('-', 30));
            }
        }

        Console.WriteLine("Четвертий потік: Звіт створено.");
    }

    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        int limit = (int)Math.Sqrt(number);

        for (int i = 3; i <= limit; i += 2)
            if (number % i == 0)
                return false;

        return true;
    }
}
