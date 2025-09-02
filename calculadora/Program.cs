namespace calculadora;

class Program
{
    static void Main(string[] args)
    {
        //paso 0: declarar las variables.
        // tipos de datos: int, float, char, bool
        int n1, n2;
        int r;
        
        //paso 1: pedir números.
        Console.WriteLine("Ingrese un número: ");
        n1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese otro número: ");
        n2 = int.Parse(Console.ReadLine());

        //paso 2: realizar el cálculo.
        r = n1 + n2;

        //paso 3: mostrar el resultado.
        Console.WriteLine("El resultado de la suma es: " + r);
    }
}
