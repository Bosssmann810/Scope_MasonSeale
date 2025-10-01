using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Scope_MasonSeale
{

    internal class Program
    {
        static Random movement = new Random();
        static (int, int) position = (10, 10);
        static bool red = true;

        static void Main(string[] args)
        {
            Console.Clear();
            Console.CursorVisible = false;
            while (true)
            {
                Console.SetCursorPosition(position.Item1, position.Item2);

                redorgree();
                Console.WriteLine(" ");
                move();
                Thread.Sleep(10);
            }
        }
        static void redorgree()
        {
            if(red == true)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                red = false;
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Green;
                red = true;
            }
        }
        static void move()
        {
            int randomnumber = movement.Next(1, 4);
            if (randomnumber == 1)
            {
                position.Item1 += 1;
                if(position.Item1 >= 20)
                {
                    position.Item1 -= 1;
                }
                return;
            }
            if (randomnumber == 2)
            {
                position.Item1 -= 1;
                if (position.Item1 <= 0)
                {
                    position.Item1 += 5;
                }
                return;
            }
            if (randomnumber == 3)
            {
                position.Item2 += 1;
                if(position.Item2 >= 20)
                {
                    position.Item2 -= 10;
                }
                return;
            }
            if (randomnumber == 4)
            {
                position.Item2 -= 2;
                if (position.Item2 <= -20)
                {
                    position.Item2 += 10;
                }
                return;
            }
        }
    }
}
