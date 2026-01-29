using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        // --- Завдання 4: Генерація 10 000 чисел ---
        Console.WriteLine("=== Завдання 4: Статистика чисел ===");
        Random rng = new Random();
        int[] numbers = Enumerable.Range(0, 10000).Select(_ => rng.Next(-1000, 1001)).ToArray();

        var evenNums = numbers.Where(n => n % 2 == 0).Select(n => n.ToString());
        var oddNums = numbers.Where(n => n % 2 != 0).Select(n => n.ToString());

        File.WriteAllLines("even.txt", evenNums);
        File.WriteAllLines("odd.txt", oddNums);

        Console.WriteLine($"Всього: 10000. Парних: {evenNums.Count()}, Непарних: {oddNums.Count()}.");

        // --- Завдання 5: Пошук у файлі ---
        Console.WriteLine("\n=== Завдання 5: Пошук слова ===");
        Console.Write("Введіть шлях до текстового файлу: ");
        string path5 = Console.ReadLine();

        if (File.Exists(path5))
        {
            string text = File.ReadAllText(path5);
            Console.Write("Введіть слово для пошуку: ");
            string word = Console.ReadLine();

            int count = Regex.Matches(text, @"\b" + word + @"\b").Count;
            Console.WriteLine($"Знайдено входжень: {count}");

            char[] charArray = word.ToCharArray();
            Array.Reverse(charArray);
            string reverseWord = new string(charArray);
            int revCount = Regex.Matches(text, @"\b" + reverseWord + @"\b").Count;
            Console.WriteLine($"Знайдено 'навпаки' ({reverseWord}): {revCount}");
        }

        // --- Завдання 6: Статистика тексту ---
        Console.WriteLine("\n=== Завдання 6: Аналіз файлу ===");
        Console.Write("Введіть шлях до файлу: ");
        string path6 = Console.ReadLine();

        if (File.Exists(path6))
        {
            string content = File.ReadAllText(path6);
            string vowels = "aeiouyаеєиіїоуюя";
            string consonants = "bcdfghjklmnpqrstvwxzбвгґджзйклмнпрстфхцчшщ";

            int sentences = content.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
            int upper = content.Count(char.IsUpper);
            int lower = content.Count(char.IsLower);
            int digits = content.Count(char.IsDigit);
            int vCount = content.Count(c => vowels.Contains(char.ToLower(c)));
            int cCount = content.Count(c => consonants.Contains(char.ToLower(c)));

            Console.WriteLine($"Речень: {sentences}");
            Console.WriteLine($"Велика / Мала: {upper} / {lower}");
            Console.WriteLine($"Голосних / Приголосних: {vCount} / {cCount}");
            Console.WriteLine($"Цифр: {digits}");
        }
        else Console.WriteLine("Файл не знайдено.");

        Console.WriteLine("\nГотово! Натисніть клавішу...");
        Console.ReadKey();
    }
}
