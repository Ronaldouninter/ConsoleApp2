using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Dame la tabal de multiplicar");
            //int tabla = Convert.ToInt32(Console.ReadLine());

            //for (int i = 1; i <=10; i++)
            //{
            //    Console.WriteLine($"{tabla} x {i}= {tabla*i}");
            //}
            //Console.ReadKey();
            int numero = 1;
            int suma = 0;

            while (numero<=20)
            {
                if (numero%2==0)
                {
                    Console.WriteLine(numero);
                    suma = suma + numero;
                }
                numero++;
            }
            Console.WriteLine($"La suma de esos numeros es :{suma}");
            Console.ReadKey();
        }
    }
}
