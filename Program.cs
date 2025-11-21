using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Reference reference = new Reference("1 Nephi", 3, 7);

        string scriptureText = "And it came to pass that I, Nephi, said unto my father: " +
        "\"I will go and do the things which the Lord hath commanded; for I know that the Lord " +
        "giveth no commandments unto the children of men, save he shall prepare a way for them " +
        "that they may accomplish the thing which he commandeth them.\"";

        Scripture scripture = new Scripture(reference, scriptureText);

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine("\nPress Enter to hide words or type 'quit' to exit:");
            string input = Console.ReadLine().Trim().ToLower();

            if (input == "quit")
            {
                break;
            }

            if (scripture.AllWordsHidden())
            {
                break;
            }

            scripture.HideRandomWords();
        }

        Console.WriteLine("\nAll words are hidden. Press Enter to exit.");
        Console.ReadLine();
    }
}