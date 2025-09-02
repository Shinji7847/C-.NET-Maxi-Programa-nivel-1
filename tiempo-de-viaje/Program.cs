namespace tiempo_de_viaje;

class Program
{
    static void Main(string[] args)
    {
        float d, vprom, tiempo_de_viaje;

        Console.WriteLine("Por favor, ingrese la distancia de viaje en kilometros: ");
        d = float.Parse(Console.ReadLine());

        Console.WriteLine("Por favor, ingrese la velocidad promedio de viaje: ");
        vprom = float.Parse(Console.ReadLine());

        tiempo_de_viaje = (d / vprom);

        Console.WriteLine("El tiempo de viaje será de: " + tiempo_de_viaje.ToString("0.00") + " horas");
    }
}
