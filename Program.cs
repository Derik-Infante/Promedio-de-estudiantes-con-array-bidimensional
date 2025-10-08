using System;

namespace MyApp // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[,] calificaciones = new double[4, 3];
            double suma, Promedio;
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine($"\n ingrese las calificaciones de los estudiates {i + 1}");

                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Asignatura {j + 1}: ");
                    calificaciones[i, j] = double.Parse(Console.ReadLine()!);
                }

            }

            //Promedio de calificaciones por alumnos
            Console.WriteLine("\nPromedio de los alumnos");
            for (int i = 0; i < 4; i++)
            {
                suma = 0;
                for (int j = 0; j < 3; j++)
                {
                    suma += calificaciones[i, j];
                }
                Promedio = suma / 3;

                Console.WriteLine($"Promedio del estudiante {i + 1}: {Promedio}");
            }
            //Promedio de calificaciones por asignatura
            Console.WriteLine("\n Promedio de las asignaturas");
            for (int i = 0; i < 3; i++)
            {
                suma = 0;
                for (int j = 0; j < 4; j++)
                {
                    suma += calificaciones[j, i];
                }
                Promedio = suma / 4;

                Console.WriteLine($"Promedio de la asignatura {i + 1}: {Promedio}");
            }
        }
    }
}
