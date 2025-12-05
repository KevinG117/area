using System;

class Program
{
    static void Main(string[] args)
    {
        // Instanciar un rectángulo (ejemplo: 10 x 5)
        Rectangulo r = new Rectangulo(10, 5);

        // Imprimir en consola el área y el perímetro
        Console.WriteLine("Área del rectángulo: " + r.CalcularArea());
        Console.WriteLine("Perímetro del rectángulo: " + r.CalcularPerimetro());
    }
}