using System;
using System.Diagnostics.Tracing;
using System.Security.Cryptography.X509Certificates;
class MainClass
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("Введите слово: ");
            string word = Console.ReadLine();
            Console.Write("Введите количество эха: ");
            var Tempcount = Console.ReadLine();
            if (Tempcount.Length != 0)
            {
                int count = int.Parse(Tempcount);
                Main1(word, count);
            }
            else
            {
                int count = 0;
                Main1(word, count);
            }
        }
    }
    public static void Main1(string word, int count)
    {
        Console.Write("Введите уменьшение слова от эха: ");
        var Tempmodif = Console.ReadLine();
        if (Tempmodif.Length != 0)
        {
            int modif = int.Parse(Tempmodif);
            Main2(word, count, modif);
        }
        else
        {
            int modif = -1;
            Main2(word, count, modif);
        }
    }
    public static void Main2(string word, int count, int modif) { 
        if (modif >= 0 && count > 0 && word.Length != 0)
        {
        Echo(word, count, modif);
        }
        else
        {
        Console.ForegroundColor = ConsoleColor.Red;
            if (modif < 0)
        {
            Console.WriteLine("\nУменьшение не должно быть меньше 0\n");
        }
        if (count <= 0)
        {
            Console.WriteLine("\nКоличество эхо не должно быть меньше или равно 0\n");
        }
        if (word.Length == 0)
        {
            Console.WriteLine("\nСлово не должно быть пустым\n");
        }
    Console.ResetColor();
    }
}
    static void Echo(string Eword, int Ecount, int Emodif)
    {
        var NewWord = Eword;
        if (Emodif < Eword.Length)
        {
            NewWord = Eword.Remove(0, Emodif);
            if (Ecount > 0)
            {
                Console.WriteLine(NewWord);
                Ecount--;
                Echo(NewWord, Ecount, Emodif);
            }
        }
        else
        {
            if(Emodif < 0) 
            { 
            Console.WriteLine("Эхо не может быть пустым");
            }
        }
    }
}