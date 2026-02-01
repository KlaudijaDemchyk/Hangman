using System;
using System.Text;

namespace Hangman
{
    internal class Program
    {
        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            string secretWord = "собака"; 
            int attemptsLeft = 6;

            bool[] opened = new bool[secretWord.Length];
            string usedLetters = "";

            Console.WriteLine("Вітаємо! Спробуйте вгадати зашифроване слово!");
            Console.WriteLine("Кількість літер у слові: " + secretWord.Length);
            Console.WriteLine("Кількість можливих невірних спроб: " + attemptsLeft);
            Console.WriteLine();

            while (attemptsLeft > 0 && !AllOpened(opened))
            {
                Console.Write("Зашифроване слово: ");
                PrintMasked(secretWord, opened);

                Console.Write("Введіть вашу літеру: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Введіть одну літеру.");
                    Console.WriteLine();
                    continue;
                }

                char letter = char.ToLower(input.Trim()[0]);

                if (usedLetters.IndexOf(letter) >= 0)
                {
                    Console.WriteLine("Ви вже вводили цю літеру. Спробуйте іншу.");
                    Console.WriteLine();
                    continue;
                }

                usedLetters += letter;

                bool found = false;
                string positionsText = ""; 

                for (int i = 0; i < secretWord.Length; i++)
                {
                    if (char.ToLower(secretWord[i]) == letter)
                    {
                        opened[i] = true;
                        found = true;
                        int pos1 = i + 1;

                        if (positionsText.Length > 0)
                            positionsText += ",";

                        positionsText += pos1;
                    }
                }

                if (!found)
                {
                    attemptsLeft--;
                    Console.WriteLine("Такої літери немає! Залишилось спроб: " + attemptsLeft);
                }
                else
                {
                    Console.WriteLine("Така літера є у слові! Позиція літери: " + positionsText);
                }

                Console.WriteLine();
            }

            if (AllOpened(opened))
            {
                Console.WriteLine("Вітаємо, ви вгадали слово! Зашифроване слово: " + secretWord + ".");
            }
            else
            {
                Console.WriteLine("На жаль, спроби закінчились. Загадане слово: " + secretWord + ".");
            }

            Console.WriteLine("Дякуємо за гру.");
        }

        static void PrintMasked(string word, bool[] opened)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (opened[i])
                    Console.Write(word[i]);
                else
                    Console.Write('_');

                if (i < word.Length - 1)
                    Console.Write(' ');
            }
            Console.WriteLine();
        }

        static bool AllOpened(bool[] opened)
        {
            for (int i = 0; i < opened.Length; i++)
            {
                if (!opened[i])
                    return false;
            }
            return true;
        }
    }
}
