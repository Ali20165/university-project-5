using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mohit_mashat
{
    class Program
    {
        public static void Mohit()
        {
            Console.Write("Enter a number : ");
            int a = Int32.Parse(Console.ReadLine());
            Console.Write("Enter a number : ");
            int b = Int32.Parse(Console.ReadLine());
            Console.Write("Enter a number : ");
            int c = Int32.Parse(Console.ReadLine());
            int m = a + b + c;
            Console.WriteLine(" mohit is"   + m);

            

        } 


        public static void Masahat()
        {
            
            Console.WriteLine("Enter a number : ");
            double k = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter a number : ");
            double j = double.Parse(Console.ReadLine());

            double w =   k * j /2 ;
            Console.WriteLine("mashat is "  + w );


        }
        static void Main(string[] args)
        {
            Masahat();

            Mohit();

            Console.ReadKey();
            
        }
    }
}
