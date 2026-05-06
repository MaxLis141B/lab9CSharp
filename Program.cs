using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace AllTasksConsole
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Group { get; set; }
        public int G1 { get; set; }
        public int G2 { get; set; }
        public int G3 { get; set; }

        public Student(string ln, string fn, string pn, string gr, int g1, int g2, int g3)
        {
            LastName = ln; FirstName = fn; Patronymic = pn; Group = gr;
            G1 = g1; G2 = g2; G3 = g3;
        }

        public bool Passed() => G1 >= 51 && G2 >= 51 && G3 >= 51;

        public override string ToString() =>
            $"{LastName,-12} {FirstName,-10} {Patronymic,-12} Група: {Group,-6} Оцінки: {G1}, {G2}, {G3}";
    }

    public class Song
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public double DurationSec { get; set; }

        public Song(string title, string artist, double durationSec)
        {
            Title = title; Artist = artist; DurationSec = durationSec;
        }

        public override string ToString() =>
            $"  🎵 {Title,-30} | {Artist,-20} | {(int)DurationSec / 60}:{DurationSec % 60:00}";
    }

    public class Disc
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public Hashtable Songs { get; } = new Hashtable();

        public Disc(string id, string title, string artist)
        {
            Id = id; Title = title; Artist = artist;
        }

        public void AddSong(Song s)
        {
            if (!Songs.ContainsKey(s.Title))
                Songs[s.Title] = s;
            else
                Console.WriteLine($"⚠️ Пісня \"{s.Title}\" вже є на диску.");
        }

        public bool RemoveSong(string title)
        {
            if (Songs.ContainsKey(title))
            {
                Songs.Remove(title);
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"\n💿 [{Id}] {Title}");
            sb.AppendLine($"   Виконавець: {Artist}");
            sb.AppendLine($"   Кількість пісень: {Songs.Count}");
            sb.AppendLine("   ─────────────────────────────");

            if (Songs.Count == 0)
                sb.AppendLine("   (порожньо)");
            else
                foreach (Song s in Songs.Values)
                    sb.AppendLine(s.ToString());

            return sb.ToString();
        }
    }

    public class MusicCatalog
    {
        private readonly Hashtable Catalog = new Hashtable();
        private int _nextId = 1;

        public void AddDisc(string title, string artist)
        {
            string id = $"D{_nextId++:D3}";
            Catalog[id] = new Disc(id, title, artist);
            Console.WriteLine($"✅ Диск додано: [{id}] {title} — {artist}");
        }

        public bool RemoveDisc(string id)
        {
            if (Catalog.ContainsKey(id))
            {
                Catalog.Remove(id);
                Console.WriteLine($"✅ Диск [{id}] видалено.");
                return true;
            }
            Console.WriteLine("❌ Диск не знайдено.");
            return false;
        }

        public bool AddSong(string discId, string title, string artist, double durationSec)
        {
            if (Catalog[discId] is Disc disc)
            {
                disc.AddSong(new Song(title, artist, durationSec));
                return true;
            }
            Console.WriteLine("❌ Диск не знайдено.");
            return false;
        }

        public bool RemoveSong(string discId, string songTitle)
        {
            if (Catalog[discId] is Disc disc)
            {
                if (disc.RemoveSong(songTitle))
                {
                    Console.WriteLine($"✅ Пісню \"{songTitle}\" видалено.");
                    return true;
                }
                Console.WriteLine("❌ Пісню не знайдено на цьому диску.");
            }
            else
                Console.WriteLine("❌ Диск не знайдено.");
            return false;
        }

        public void ViewCatalog()
        {
            Console.WriteLine($"\n📚 КАТАЛОГ ({Catalog.Count} дисків):");
            Console.WriteLine("═══════════════════════════════════════");

            if (Catalog.Count == 0)
            {
                Console.WriteLine("   (каталог порожній)");
                return;
            }

            foreach (Disc d in Catalog.Values)
                Console.WriteLine(d);
        }

        public void ViewDisc(string id)
        {
            if (Catalog[id] is Disc d)
                Console.WriteLine(d);
            else
                Console.WriteLine("❌ Диск не знайдено.");
        }

        public void SearchByArtist(string artist)
        {
            Console.WriteLine($"\n🔍 Пошук: \"{artist}\"");
            Console.WriteLine("───────────────────────────────────");

            bool found = false;
            foreach (Disc d in Catalog.Values)
            {
                foreach (Song s in d.Songs.Values)
                {
                    if (string.Equals(s.Artist, artist, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"  [{d.Id}] {d.Title}");
                        Console.WriteLine($"    {s}");
                        found = true;
                    }
                }
            }

            if (!found)
                Console.WriteLine("  Записів не знайдено.");
        }

        public void ListDiscs()
        {
            if (Catalog.Count == 0)
            {
                Console.WriteLine("   (немає дисків)");
                return;
            }
            Console.WriteLine("   Доступні диски:");
            foreach (Disc d in Catalog.Values)
                Console.WriteLine($"   • [{d.Id}] {d.Title} — {d.Artist}");
        }

        public void ListSongs(string discId)
        {
            if (Catalog[discId] is Disc d)
            {
                if (d.Songs.Count == 0)
                {
                    Console.WriteLine("   (на диску немає пісень)");
                    return;
                }
                Console.WriteLine("   Пісні на диску:");
                foreach (Song s in d.Songs.Values)
                    Console.WriteLine($"   • \"{s.Title}\" — {s.Artist}");
            }
            else
                Console.WriteLine("❌ Диск не знайдено.");
        }
    }

    public class Program
    {
        static MusicCatalog musicCatalog = new MusicCatalog();
        static List<Student> students = new List<Student>
        {
            new Student("Петренко", "Іван", "Сергійович", "КІ-101", 85, 72, 90),
            new Student("Сидоренко", "Олег", "Петрович", "КІ-101", 45, 60, 55),
            new Student("Коваленко", "Марія", "Іванівна", "ФК-202", 90, 88, 95),
            new Student("Бондаренко", "Андрій", "Миколайович", "ФК-202", 30, 40, 50)
        };

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = " Лабораторна робота: Колекції C#";

            while (true)
            {
                Console.Clear();
                ShowMainMenu();
                string choice = Console.ReadLine()?.Trim();

                Console.WriteLine();

                switch (choice)
                {
                    case "1": Task1_Menu(); break;
                    case "2": Task2_Menu(); break;
                    case "3": Task3_Menu(); break;
                    case "4": Task4_Menu(); break;
                    case "0":
                        Console.WriteLine("👋 До побачення!");
                        return;
                    default:
                        Console.WriteLine("⚠️ Невідома команда.");
                        break;
                }

                Console.WriteLine("\n🔙 Натисніть Enter для продовження...");
                Console.ReadLine();
            }
        }

        static void ShowMainMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║     ЛАБОРАТОРНА РОБОТА: КОЛЕКЦІЇ       ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine("\n📋 ОБЕРІТЬ ЗАВДАННЯ:");
            Console.WriteLine("  1️⃣  Завдання 1: Формула (Stack)");
            Console.WriteLine("  2️⃣  Завдання 2: Студенти (Queue)");
            Console.WriteLine("  3️⃣  Завдання 3: Stack/Queue (ArrayList)");
            Console.WriteLine("  4️⃣  Завдання 4: Музичний каталог (Hashtable)");
            Console.WriteLine("  0️⃣  Вихід");
            Console.Write("\nВаш вибір → ");
        }

        static int Mod10(int value) => ((value % 10) + 10) % 10;

        static int EvaluateWithStack(string formula)
        {
            var stack = new Stack<string>();
            formula = formula.Replace(" ", "");

            foreach (char c in formula)
            {
                if (c == ',') continue;
                if (char.IsDigit(c)) stack.Push(c.ToString());
                else if (c == 'p' || c == 'm') stack.Push(c.ToString());
                else if (c == '(') stack.Push("(");
                else if (c == ')')
                {
                    int b = int.Parse(stack.Pop());
                    int a = int.Parse(stack.Pop());
                    stack.Pop();
                    string op = stack.Pop();
                    int res = op == "p" ? (a + b) % 10 : Mod10(a - b);
                    stack.Push(res.ToString());
                }
            }
            return int.Parse(stack.Pop());
        }

        static void Task1_Menu()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("  ЗАВДАННЯ 1: Обчислення формули (Stack)");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("\nФормат: p(a,b)=(a+b)%10, m(a,b)=(a-b) mod 10");
            Console.WriteLine("Приклад: m(9,p(p(3,5),m(3,8))) = 6");
            Console.WriteLine("\n1. Тестовий приклад");
            Console.WriteLine("2. Ввести свою формулу");
            Console.Write("\nВибір → ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                string formula = "m(9,p(p(3,5),m(3,8)))";
                try
                {
                    int result = EvaluateWithStack(formula);
                    Console.WriteLine($"\n✅ Формула: {formula}");
                    Console.WriteLine($"✅ Результат: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Помилка: {ex.Message}");
                }
            }
            else if (choice == "2")
            {
                Console.Write("\nВведіть формулу: ");
                string formula = Console.ReadLine()?.Trim();
                try
                {
                    int result = EvaluateWithStack(formula);
                    Console.WriteLine($"\n✅ Результат: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Помилка: {ex.Message}");
                }
            }
        }

        static void Task2_Menu()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════");
            Console.WriteLine("  ЗАВДАННЯ 2: Студенти (Queue)");
            Console.WriteLine("══════════════════════════════════════════");

            var passed = new Queue<Student>();
            var failed = new Queue<Student>();

            foreach (var s in students)
            {
                if (s.Passed()) passed.Enqueue(s);
                else failed.Enqueue(s);
            }

            Console.WriteLine("\n✅ Успішно здали сесію:");
            Console.WriteLine("─────────────────────────────────────");
            while (passed.Count > 0)
                Console.WriteLine("  " + passed.Dequeue());

            Console.WriteLine("\n❌ Не здали сесію:");
            Console.WriteLine("─────────────────────────────────────");
            while (failed.Count > 0)
                Console.WriteLine("  " + failed.Dequeue());
        }

        static int EvaluateWithArrayList(string formula)
        {
            var list = new ArrayList();
            formula = formula.Replace(" ", "");

            foreach (char c in formula)
            {
                if (c == ',') continue;
                if (char.IsDigit(c)) list.Add(c.ToString());
                else if (c == 'p' || c == 'm') list.Add(c.ToString());
                else if (c == '(') list.Add("(");
                else if (c == ')')
                {
                    int b = int.Parse((string)list[list.Count - 1]); list.RemoveAt(list.Count - 1);
                    int a = int.Parse((string)list[list.Count - 1]); list.RemoveAt(list.Count - 1);
                    list.RemoveAt(list.Count - 1);
                    string op = (string)list[list.Count - 1]; list.RemoveAt(list.Count - 1);
                    int res = op == "p" ? (a + b) % 10 : Mod10(a - b);
                    list.Add(res.ToString());
                }
            }
            return int.Parse((string)list[0]);
        }

        static void Task3_Menu()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════");
            Console.WriteLine("  ЗАВДАННЯ 3: ArrayList (Stack + Queue)");
            Console.WriteLine("══════════════════════════════════════════");
            Console.WriteLine("\n1. Формула (ArrayList замість Stack)");
            Console.WriteLine("2. Студенти (ArrayList замість Queue)");
            Console.Write("\nВибір → ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                string formula = "m(9,p(p(3,5),m(3,8)))";
                try
                {
                    int result = EvaluateWithArrayList(formula);
                    Console.WriteLine($"\n✅ Формула: {formula}");
                    Console.WriteLine($"✅ Результат: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Помилка: {ex.Message}");
                }
            }
            else if (choice == "2")
            {
                var passed = new ArrayList();
                var failed = new ArrayList();

                foreach (var s in students)
                {
                    if (s.Passed()) passed.Add(s);
                    else failed.Add(s);
                }

                Console.WriteLine("\n✅ Успішно здали сесію:");
                Console.WriteLine("─────────────────────────────────────");
                foreach (Student s in passed)
                    Console.WriteLine("  " + s);

                Console.WriteLine("\n❌ Не здали сесію:");
                Console.WriteLine("─────────────────────────────────────");
                foreach (Student s in failed)
                    Console.WriteLine("  " + s);
            }
        }

        static void Task4_Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("══════════════════════════════════════════");
                Console.WriteLine("  ЗАВДАННЯ 4: Музичний каталог (Hashtable)");
                Console.WriteLine("══════════════════════════════════════════");
                Console.WriteLine("\n  1 ➕ Додати диск");
                Console.WriteLine("  2 ➖ Видалити диск");
                Console.WriteLine("  3 🎵 Додати пісню");
                Console.WriteLine("  4 🗑  Видалити пісню");
                Console.WriteLine("  5 📚 Весь каталог");
                Console.WriteLine("  6 💿 Переглянути диск");
                Console.WriteLine("  7 🔍 Пошук за виконавцем");
                Console.WriteLine("  0 ↩️  Назад в головне меню");
                Console.Write("\nВибір → ");

                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        Console.Write("Назва альбому: ");
                        string title = Console.ReadLine()?.Trim();
                        Console.Write("Виконавець: ");
                        string artist = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(artist))
                            musicCatalog.AddDisc(title, artist);
                        break;

                    case "2":
                        musicCatalog.ListDiscs();
                        Console.Write("\nID диску: ");
                        string id = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(id))
                            musicCatalog.RemoveDisc(id);
                        break;

                    case "3":
                        musicCatalog.ListDiscs();
                        Console.Write("\nID диску: ");
                        string discId = Console.ReadLine()?.Trim();
                        Console.Write("Назва пісні: ");
                        string songTitle = Console.ReadLine()?.Trim();
                        Console.Write("Виконавець: ");
                        string songArtist = Console.ReadLine()?.Trim();
                        Console.Write("Тривалість (сек): ");
                        if (double.TryParse(Console.ReadLine(), out double duration))
                            musicCatalog.AddSong(discId, songTitle, songArtist, duration);
                        break;

                    case "4":
                        musicCatalog.ListDiscs();
                        Console.Write("\nID диску: ");
                        string dId = Console.ReadLine()?.Trim();
                        musicCatalog.ListSongs(dId);
                        Console.Write("\nНазва пісні: ");
                        string sTitle = Console.ReadLine()?.Trim();
                        musicCatalog.RemoveSong(dId, sTitle);
                        break;

                    case "5":
                        musicCatalog.ViewCatalog();
                        break;

                    case "6":
                        musicCatalog.ListDiscs();
                        Console.Write("\nID диску: ");
                        string viewId = Console.ReadLine()?.Trim();
                        musicCatalog.ViewDisc(viewId);
                        break;

                    case "7":
                        Console.Write("Виконавець: ");
                        string searchArtist = Console.ReadLine()?.Trim();
                        musicCatalog.SearchByArtist(searchArtist);
                        break;

                    case "0":
                        return;
                }

                Console.WriteLine("\n🔙 Натисніть Enter...");
                Console.ReadLine();
            }
        }
    }
}