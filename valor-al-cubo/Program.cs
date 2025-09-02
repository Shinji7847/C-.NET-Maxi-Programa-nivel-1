namespace valor_al_cubo;

class Program
{
    static void Main(string[] args)
    {
        double n1, resultado;

        Console.WriteLine("Ingrese un número: ");
        n1 = int.Parse(Console.ReadLine());

        resultado = n1 * n1 * n1;

        Console.WriteLine("Este número " + n1 + " al cubo resulta: " + resultado);

    }
}
