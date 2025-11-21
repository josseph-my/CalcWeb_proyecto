using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CalculadoraWeb
{
    public class ClsOperaciones
    {
        public static float valor1 { get; set; }
        public static float valor2 { get; set; }
        public static int valorInt { get; set; }

        public static bool sumar = false;
        public static bool restar = false;
        public static bool multiplicar = false;
        public static bool dividir = false;
        public static bool factorial = false;
        public static bool exponente2 = false;
        public static bool exponente3 = false;



        public static float metodo_sumar(float v1, float v2)
        {
            return v1 + v2;
        }

        public static float metodo_restar(float v1, float v2)
        {
            return v1 - v2;
        }
        public static float metodo_multiplicar(float v1, float v2)
        {
            return v1 * v2;
        }
        public static float metodo_dividir(float v1, float v2)
        {
            return v1 / v2;
        }
        public static float metodo_exponente(float v1, float v2)
        {
            return (float)Math.Pow(v1, v2);
        }
        public static float metodo_raiz(float v1)
        {
            return (float)Math.Sqrt(v1);
        }
        public static long metodo_factorial(int v1)
        {
            if (v1 < 0)
                return -1; // factorial no definido para negativos

            // límite para que no desborde long: 20! cabe en long; 21! no.
            if (v1 > 20)
                return -1;

            long result = 1;
            for (int i = 2; i <= v1; i++)
            {
                result *= i;
            }
            return result;

        }
        public static long metodo_fibbonaci(float v1)
        {
            if (v1 < 0)
                return -1;

            // límite seguro para long
            if (v1 > 92)
                return -1;

            if (v1 == 0) return 0;
            if (v1 == 1) return 1;

            long a = 0;
            long b = 1;
            for (int i = 2; i <= v1; i++)
            {
                long tmp = a + b;
                a = b;
                b = tmp;
            }
            return b;
        }

    }
}