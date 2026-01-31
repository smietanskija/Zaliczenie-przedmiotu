using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace _7_Smietanski
{
    internal class Program
    {

        public static void zad1()
        {
            Console.WriteLine("Zadanie 1");
            Console.Write("Podaj tekst: ");
            string s = Console.ReadLine();

            foreach (char c in s)
                if (Char.IsDigit(c))
                {
                    Console.Write(c + "");
                }
        }
        public static void zad2()
        {
            Console.WriteLine("Zadanie 2");
            Console.WriteLine("Podaj tekst: ");
            string s = Console.ReadLine();

           StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                if (Char.IsDigit(c))
                {
                    sb.Append(c);
                }else if (sb.Length > 0)
                {
                    Console.WriteLine(sb.ToString());
                    sb.Clear();
                }
               
            }
            if (sb.Length > 0)
            {
                Console.WriteLine(sb.ToString());
            }
        }
        public static void zad5()
        {
            Console.WriteLine("Zadanie 5");
            Console.Write("Podaj liczby oddzielone przecinkami: ");
            string s = Console.ReadLine();

            while (s.Contains(","))
            {
                int i = s.IndexOf(",");
                string part = s.Substring(0, i);
                s = s.Remove(0, i + 1);

                int x = Int32.Parse(part);
                Console.WriteLine($"{x} = {x * x}");
            }

            int ostatni = Int32.Parse(s);
            Console.WriteLine($"{ostatni} = {ostatni * ostatni}");
        }

        public static void zad6()
        {
            Console.WriteLine("Zadanie 6");
            Console.Write("Podaj liczby oddzielone przecinkami: ");
            int[] t = Console.ReadLine().Split(',').Select(x => Int32.Parse(x)).ToArray();

            foreach (int x in t)
                Console.WriteLine($"Kwadrat {x} = {x * x}");

        }

        public static void zad7() 
        {
            Console.WriteLine("Zadanie 7");

            Console.WriteLine("Podaj liczby oddzielone przecinkami: ");
            int[] t = Console.ReadLine().Split(',').Select(x => x == "" ? "0" : x).Select(Int32.Parse).ToArray();

            foreach (int x in t)
                Console.WriteLine($"Kwadrat {x} = {x * x}");

        }
        public static void zad8() 
        {
            Console.WriteLine("Zadanie 8");

            double x = 1234.5678;
            CultureInfo[] Kultury =
            {
                new CultureInfo("pl-PL"),//polska
                new CultureInfo("en-GB"),// Wielka brytannia
                new CultureInfo("en-US"),//usa
                new CultureInfo("he-IL"),//israel
                new CultureInfo("ar-SA"),//Saudi Arabia
                new CultureInfo("ja-JP"),//japonia
                new CultureInfo("de-DE"),//germnay
                new CultureInfo("fr-CA"),//france
                new CultureInfo("ce-RU"),//rosja
            };
            foreach (var c in Kultury)
                Console.WriteLine($"{c.Name} = {x.ToString("C", c)}");


        }
        public static void zad9()
        {
            Console.WriteLine("Zadanie 8");

            DateTime dt = DateTime.Now;
            CultureInfo[] Kultury =
            {
                new CultureInfo("pl-PL"),//polska
                new CultureInfo("en-GB"),// Wielka brytannia
                new CultureInfo("en-US"),//usa
                new CultureInfo("he-IL"),//israel
                new CultureInfo("ar-SA"),//Saudi Arabia
                new CultureInfo("ja-JP"),//japonia
                new CultureInfo("de-DE"),//germnay
                new CultureInfo("fr-CA"),//france
                new CultureInfo("ce-RU"),//rosja
            };
            foreach (var c in Kultury)
                Console.WriteLine($"{c.Name} = {dt.ToString("F", c)}");

        }

        static void Main(string[] args)
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("~~~~ |MENU| ~~~~");
                    Console.WriteLine("1 - zadanie nr1");
                    Console.WriteLine("2 - zadanie nr2");
                    Console.WriteLine("5 - zadanie nr5");
                    Console.WriteLine("6 - zadanie nr6");
                    Console.WriteLine("7 - zadanie nr7");
                    Console.WriteLine("8 - zadanie nr8");
                    Console.WriteLine("9 - zadanie nr9");
                    Console.WriteLine("0 - Wyjscie");
                    Console.WriteLine("Wybierz zadanie po przez wpisanie numeru");


                    string choice = Console.ReadLine();
                    Console.Clear();

                    switch (choice)
                    {
                        case "1": zad1(); break;
                        case "2": zad2(); break;
                        case "5": zad5(); break;
                        case "6": zad6(); break;
                        case "7": zad7(); break;
                        case "8": zad8(); break;
                        case "9": zad9(); break;
                        case "0": return;
                        default:
                            Console.WriteLine("nie ma takeigo zadania");
                            break;
                    }

                    Console.WriteLine("\nNaciśnij ENTER...");
                    Console.ReadLine();
                }
            }
        
    }
}










