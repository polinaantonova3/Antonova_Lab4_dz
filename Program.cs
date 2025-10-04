namespace Antonova_Lab4_dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#1
            string[] mas = ["sword", "shield", "potion", "sword", "potion", "potion"];
            foreach (string i in mas) { Console.Write($"{i} "); }
            Console.WriteLine();
            //#2
            int[] numbers = [10, 20, 15, 30, 25];
            int result = 0;
            foreach (int i in numbers) { result += i; }
            Console.WriteLine(result);
            //#3
            int[] number = [1, 3, 7, 2, 5];
            int maxel = number[0];
            foreach (int i in number)
            {
                if (i > maxel) { maxel = i; }
            }
            Console.WriteLine(maxel);
            //#4
            int[] mass = [1, 2, 3, 4, 5];
            int s1 = 0;
            int s2 = 0;
            foreach (int i in mass)
            {
                if (i % 2 == 0) { s1++; }
                else { s2++; }
            }
            Console.WriteLine(s1);
            Console.WriteLine(s2);
            //#5
            int[] masss = [120, 95, 110, 105, 100];
            int minel = masss[0];
            foreach (int i in masss)
            {
                if (i < minel) { minel = i; }
            }
            Console.WriteLine(minel);
            //#6
            string[] massss = ["win", "loss", "win", "win", "loss"];
            int r1 = 0;
            int r2 = 0;
            foreach (string i in massss)
            {
                if (i == "win") { r1++; }
                else { r2++; }
            }
            Console.WriteLine(r1);
            Console.WriteLine(r2);
            //#7
            int[] mas1 = [15, 20, 25, 30, 10];
            int h = 0;
            foreach (int i in mas1) { h += i; }
            Console.WriteLine(h / mas1.Length);
            //#8
            List<string> spisok = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
            for (int i = 0; i < spisok.Count; i++)
            {
                if (spisok[i] == "Ласточка") { spisok[i] = "Кошка"; }
            }
            foreach (string i in spisok) { Console.Write($"{i} "); }
            Console.WriteLine();
            //#9
            List<string> spisok1 = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            List<string> spisok2 = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
            for (int i = 0; i < spisok1.Count; i++) { Console.WriteLine($"{spisok2[i]}: {spisok1[i]}"); }
        }
    }
}
