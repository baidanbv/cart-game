using System;
using System.Text;

namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8; 

            Console.WriteLine("Skriv inn et kortnummer (1-52): ");
            string consoleValue = "";

            while (!uint.TryParse(consoleValue, out uint cardNum) || cardNum < 1 || cardNum > 52)
            {
                Console.WriteLine("Ugyldig input. Vennligst skriv et tall mellem 1 og 52:");
                consoleValue = Console.ReadLine();
                Console.Clear();
            }

            uint cardNumber = Convert.ToUInt32(consoleValue);

            uint rang = ((cardNumber - 1) % 13) + 1;

            string suit = cardNumber switch
            {
                <= 13 => "spar",
                <= 26 => "ruder",
                <= 39 => "klør",
                <= 52 => "hjerter"
            };

            string cardName = rang switch
            {
                1 => "ess",
                11 => "knekt",
                12 => "dame",
                13 => "konge",
                _ => rang.ToString()
            };

            Console.WriteLine($"{cardName}-{suit}.jpg");
        }
    }
}
