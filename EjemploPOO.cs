using System;

namespace INF512_Unidad1_POO
{
    public class Estudiante
    {
        // Atributos privados 
        private string nombre;
        private int edad;
        private double promedio;

        // Constructor
        public Estudiante(string nombre, int edad, double promedio)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.promedio = promedio;
        }

        // Método getter 
        public string Nombre { get { return nombre; } }

        // Método para mostrar información
        public void MostrarInfo()
        {
            Console.WriteLine($"Estudiante: {Nombre}, Edad: {edad}, Promedio: {promedio:F2}");
        }

        //metodo para verificar la aprobación 
        public bool Aprueba(double minimo = 7.0)
        {
            return promedio >= minimo;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Estudiante est1 = new Estudiante("Juan Pérez", 20, 8.5);
            Estudiante est2 = new Estudiante("María Gómez", 21, 6.8);
            
            est1.MostrarInfo();
            Console.WriteLine($"¿Aprueba? {est1.Aprueba():yes/no}");
            
            est2.MostrarInfo();
            Console.WriteLine($"¿Aprueba? {est2.Aprueba():yes/no}");
        }
    }
}
