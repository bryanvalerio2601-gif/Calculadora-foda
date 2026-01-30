using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora_mucho_locona
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Escolha um numero:");

            double Numero1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Escolha outro numero:");

            double Numero2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Escolha uma Operação:");

            string Operação = Console.ReadLine();

            double Resultado = 0;

            if (Operação == "+")

                    Resultado = Numero1 + Numero2;

            if (Operação == "-")

                    Resultado = Numero1 - Numero2;

            if (Operação == "*")

                Resultado = Numero1 * Numero2;

            if (Operação == "/")

                    Resultado = Numero1 / Numero2;

            if (Numero1 == 0 || Numero2 == 0 && Operação == "/")

                Console.WriteLine("AI NÃO PAIZAO PORRA!!!");

            if (Operação != "+" && Operação != "-" && Operação != "*" && Operação != "/")

                Console.WriteLine("ESSA PORRA NÃO É UM OPERAÇÃO MATEMATICA SEU ANIMAL DO KRL!!!");

            else Console.WriteLine("Ta ai essa merda burrão:" + Resultado);


        }
    }
}
