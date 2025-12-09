using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string ตัวหนังสือ
            string name = "CIS";
            //int ตัวเลข
            int year = 20;
            //float ทศนิยม
            double weight = 50.0;
            float version = 1.0f;
            //bool ตรรกศาสตร์ true/false
            bool inStudent = true;

            Console.WriteLine("Hello World");
            Console.WriteLine("My name is "+name);
            Console.WriteLine("I'm " + year + " year old");
            Console.WriteLine(weight+" kg. ");
            Console.WriteLine("app versiont " +version);
            Console.WriteLine(inStudent);

            Console.WriteLine("Hello, What is your name");
            string input = Console.ReadLine();
            Console.WriteLine("Hello," + input
                + " nice to meet you");
            Console.WriteLine("How old are you?");
            string ageInput = Console.ReadLine();
            //TODO:calcuate birth year of user
            //     and display to console
            //------------------------------------
            //convert string to int
            try
            {
                int age = Int32.Parse(ageInput);
                int birthyear = 2025 - age;
                Console.WriteLine(" ho," + ageInput
                    + " So your birth year is " + birthyear);
                //if/else*switch
                /*
                 * Generastion x(Gen x): < - 1980
                 * Generastion y(Millennials): 1981 - 1996
                 * Generastion z(Gen z): 1997 - 2012
                 * Generastion Alpha: 2013 - present
                 */
                 if (birthyear >= 1965 && birthyear <= 1980)
                    Console.WriteLine("You are from Generastion X.");
                 if (birthyear >= 1981 && birthyear <= 1996)
                    Console.WriteLine("You are from Generastion Y.");
                 if (birthyear >= 1997 && birthyear <= 2012)
                    Console.WriteLine("You are from Generastion Z.");
                 if (birthyear >= 2013)
                    Console.WriteLine("You are from Generastion Alpha.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("You input wrong number.");
            }
        }
    }
}
