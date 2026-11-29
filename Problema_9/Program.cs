// Problem 9:
// A Pythagorean triplet is a set of three natural numbers, a < b < c, for which a² + b² = c².
// For example, 3² + 4² = 9 + 16 = 25 = 5².
// There exists exactly one Pythagorean triplet for which a + b + c = 1000.
// Find the product abc.

// Problema 9:
// Una terna pitagórica es un conjunto de tres números naturales, a < b < c, para los cuales a² + b² = c².
// Por ejemplo, 3² + 4² = 9 + 16 = 25 = 5².
// Existe exactamente una terna pitagórica para la cual a + b + c = 1000.
// Encuentra el producto abc.

using System;
using System.Reflection;
namespace Problema_9
{
    class Program
    {
        static int Producto(int A, int B, int C)
        {
            return A*B*C;
        }
        static int ResolucionPitagorica(int A, int B)
        {
            double Resultante = Math.Sqrt((Math.Pow(A,2) + Math.Pow(B,2)));
            return (int)Resultante;
        }
        static int BusquedaPitagorica(int Hipotenusa, int CatetoConocido)    //-> Se conoce el valor de  C(la hipotenusa) y un cateto
        {
            double Resultado = Math.Sqrt((Math.Pow(CatetoConocido, 2) + Math.Pow(Hipotenusa,2)));
            return (int)Resultado;
        }
        static bool SecuenciaMayor(int X, int Y, int Z)
        {
            if (X < Y && Y < Z)
            {
                return true;
            }
            return false;
        }
        static void Resolucion(){}
        static void Main(string[] args)
        {
            ResolucionPitagorica(3,4);
        }
    }
}