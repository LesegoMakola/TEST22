using System;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This is a string that contains multiple names separated by commas
            string msg = "Mathews, John, Peter, Tshepo, Lwazi, Thabo, Sipho, Lerato, Nthabiseng, Themba";

            // Substring(startIndex, length)
            // Start at index 8 and take 4 characters
            // This extracts "John"
            var str1 = msg.Substring(8, 4);

            // Prints the total number of characters in the string (including spaces and commas)
            Console.WriteLine("Length of the string: " + msg.Length);

            // Prints the extracted substring ("John")
            Console.WriteLine("Extracted name: " + str1);

            // Prints the first character in the string (index starts at 0)
            Console.WriteLine("First character: " + msg[0]);

            // Trim() removes spaces at the beginning and end of a string
            // It does NOT remove spaces in the middle
            Console.WriteLine("After Trim(): " + str1.Trim());

            // ToUpper() converts all letters to uppercase
            // You can also use ToLower() for lowercase
            Console.WriteLine("Uppercase version: " + str1.ToUpper().Trim());

            // Replace(oldValue, newValue)
            // This replaces "ohn" with "****" inside the string
            // Result: "Mathews, J****, Peter, Tshepo, ..."
            string strNew = msg.Replace("ohn", "****");

            Console.WriteLine("After Replace(): " + strNew);

            // IndexOf() returns the position number where the word starts
            // If the word is not found, it returns -1
            int index = msg.IndexOf("Tshepo");

            Console.WriteLine("Index of Tshepo: " + index);

            // Substring(22, 6)
            // Starting from index 22, take 6 characters
            // This extracts "Tshepo"
            Console.WriteLine("Extracted using Substring: " + msg.Substring(22, 6));

            // Prevent console from closing immediately
            Console.ReadLine();

            // The Split is used to divide a string into multiple parts (substrings)
           
            string[] strNewArray = msg.Split(new string[] { ", " }, StringSplitOptions.None);

            // Join the result into a string to print it nicely
            Console.WriteLine(String.Join("\n", strNewArray));


        }
    }
}

/*
 namespace lab1_gr2_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string msg = "Mathews, John, Peter, Tshepo, Lwazi, Bongani, Piet";

            var str1 = msg.Substring(8, 5);

            Console.WriteLine(msg.Length);

            Console.WriteLine(str1);

            Console.WriteLine(msg[22]);

            Console.WriteLine(str1.Trim());
            //
            Console.WriteLine(msg.ToLower().Trim());

            dynamic strNew = msg.Replace("ohn", "***");

            Console.WriteLine(strNew);

            strNew = msg.IndexOf("Tshepo");

            Console.WriteLine(strNew);

            Console.WriteLine(msg.Substring(22, 6) + "\n\n");


            strNew = msg.Split(", ");

            strNew = "Mathews,Kau,95,4345 Molote|***|Centurion|***|Gauteng|***|0157,0832090042";

            dynamic test1 = strNew.Split(",");

            /*
             * test1[0] = "Mathews";
             * test1[1] = "Kau";
             * test1[2] = "95";
             * test1[3] = "4345 Molote|***|Centurion|***|Gauteng|***|0157";
             * test1[2] = "0832090042";
            

            Console.WriteLine(string.Join("\n", test1));
        }
    }
}
*/