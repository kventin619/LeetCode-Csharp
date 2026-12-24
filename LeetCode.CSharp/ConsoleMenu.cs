using LeetCode.CSharp.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace LeetCode.CSharp
{
    public class ConsoleMenu
    {
        public List<string> MenuPoints { get; set; } = new List<string>();

        public int SelectedIndex { get; set; } = 0;

        public int AskInt(string title)
        {
            Console.Clear();
            Console.CursorVisible = true;

            const int width = 40;
            string horizontalLine = new string('─', width);
            string lowerLine = new string($"├{horizontalLine}┤");

            int howMuchSpacesTitle = width - 2 - title.Length;
            string spaces = new string(' ', howMuchSpacesTitle);

            while (true)
            {
                Console.WriteLine($"┌{horizontalLine}┐");
                Console.WriteLine($"│ {title}{spaces} │");
                Console.WriteLine($"└{horizontalLine}┘");

                Console.Write($" >  ");
                var isInt = int.TryParse(Console.ReadLine(), out int enterInt);

                if (isInt && enterInt > 0)
                {
                    Console.CursorVisible = false;

                    return enterInt;
                }

            }
        }

        public string AskString(string title)
        {
            Console.Clear();
            Console.CursorVisible = true;
            const int width = 40;
            string horizontalLine = new string('─', width);
            string lowerLine = new string($"├{horizontalLine}┤");

            int howMuchSpacesTitle = width - 2 - title.Length;
            string spaces = new string(' ', howMuchSpacesTitle);

            while (true)
            {
                Console.WriteLine($"┌{horizontalLine}┐");
                Console.WriteLine($"│ {title}{spaces} │");
                Console.WriteLine($"└{horizontalLine}┘");

                Console.Write($" >  ");
                var userString = Console.ReadLine();

                if (userString.Length > 1)
                {
                    Console.CursorVisible = false;

                    return userString;
                }
            }
        }


        public int ShowMenu(string title, List<string> menuList)
        {
            SelectedIndex = 0;


            while (true)
            {

                DrawMenu(title, menuList);
                var choosenKey = Navigate();

                if (choosenKey == ConsoleKey.UpArrow || choosenKey == ConsoleKey.DownArrow)
                {
                    continue;
                }
                else if (choosenKey == ConsoleKey.Enter)
                {
                    return SelectedIndex;
                }
                else if (choosenKey == ConsoleKey.Escape)
                {
                    return -1;

                }
                else
                {
                    continue;
                }



            }


        }

        // ┌ ─ ┐ │├ ┤└ ┘ ↑ ↓

        public void DrawMenu(string title, List<string> menuPoints)
        {
            Console.Clear();
            const int width = 40;
            string horizontalLine = new string('─', width);
            string lowerLine = new string($"├{horizontalLine}┤");

            int howMuchSpacesTitle = width - 2 - title.Length;
            string spaces = new string(' ', howMuchSpacesTitle);


            Console.WriteLine($"┌{horizontalLine}┐");
            Console.WriteLine($"│ {title}{spaces} │");
            //Console.WriteLine(lowerLine);
            Console.WriteLine(lowerLine);

            for (int i = 0; i < menuPoints.Count; i++)
            {
                if (SelectedIndex == i)
                {
                    Console.WriteLine($"│ > {menuPoints[i].PadRight(width - 4)} │");
                }
                else
                {
                    Console.WriteLine($"│   {menuPoints[i].PadRight(width - 4)} │");
                }
            }
            string choose = "[↑/↓] Select  [Enter] ОК  [Esc] Back";

            Console.WriteLine(lowerLine);
            Console.WriteLine($"│   {choose.PadRight(width - 4)} │");
            Console.WriteLine($"└{horizontalLine}┘");
        }

        public ConsoleKey Navigate()
        {
            var keyPressed = Console.ReadKey(true).Key;

            switch (keyPressed)
            {
                case ConsoleKey.UpArrow:
                    {
                        if (SelectedIndex == 0)
                        {
                            SelectedIndex = MenuPoints.Count - 1;
                        }
                        else
                        {
                            SelectedIndex--;
                        }
                        break;

                    }
                case ConsoleKey.DownArrow:

                    {
                        if (SelectedIndex == MenuPoints.Count - 1)
                        {
                            SelectedIndex = 0;
                        }
                        else
                        {
                            SelectedIndex++;
                        }
                        break;


                    }



                default:

                    break;

            }

            return keyPressed;
        }
    }
}