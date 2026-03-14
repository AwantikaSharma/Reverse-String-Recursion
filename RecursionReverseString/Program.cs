using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecursionReverseString
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter the string : ");
            string input = Console.ReadLine();
            char[] arr = input.ToCharArray();
            ReverseString(arr, 0, arr.Length - 1);
            string result = new string(arr); 
            Console.WriteLine("Reversed string : "+result);
        }

        static void ReverseString(char [] arr, int start, int end)
        {
            if (start >= end)
                return;

            char temp = arr[start];
            arr[start] = arr[end];
            arr[end] = temp;

            ReverseString(arr, start + 1, end - 1);
        }
    }
}
