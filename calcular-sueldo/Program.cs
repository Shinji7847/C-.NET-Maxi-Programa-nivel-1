namespace calcular_sueldo;

class Program
{
    static void Main(string[] args)
    {
        double facturado, sueldo;

        Console.WriteLine("Sr. empleado, ingrese el monto facturado: ");
        facturado = double.Parse(Console.ReadLine());

        sueldo = facturado * 0.05 + 15000;

        Console.WriteLine("El sueldo correspondiente es: " + sueldo + " pesos");
    }
}
