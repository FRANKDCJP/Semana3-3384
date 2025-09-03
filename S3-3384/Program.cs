using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3_3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //solicitar e imprimir el nombre , la edad
            //y la estatura de un alumno
            //ademas mostrar en que año nacio

            //ENTRADA (declarar variables)

            string nombre; //nombre  : juan perez
            int edad;      //edad    : 20
            float estatura; //estatura: 1.78
            int anioDEnacimiento;//año
                                 //float:12332.123456789
                                 //double:123.123456789123456789
                                 //decimal:10.123456789123456789123456789123456789

            //PROCESO (logica)
            Console.Beep(800, 500);
            Console.Beep(800, 500);
            Console.Beep(1300, 900);
            Console.Beep(900, 600);
            Console.Beep(900, 600);
            Console.Beep(800, 500);
            Console.WriteLine("ingrese su nombre: ");
            nombre = Console.ReadLine();//leer ingresando x teclado
           
            Console.WriteLine("ingrese su edad");
            edad =int.Parse(Console.ReadLine());
           
            Console.WriteLine("ingrese su estatura");
            estatura = float.Parse(Console.ReadLine());
         
            anioDEnacimiento = 2025 - edad;

            //SALIDA (mostrar los resultados)
            Console.WriteLine("Bienvenido!!!▒▒▒");
            Console.WriteLine(nombre+" tu edad es: "+edad);
            Console.WriteLine("tu naciste el año "+anioDEnacimiento);
        }
    }
}
