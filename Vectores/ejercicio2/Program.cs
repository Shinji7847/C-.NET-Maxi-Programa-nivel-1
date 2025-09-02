namespace ejercicio2;
class Program
{
    static void Main(string[] args)
    {
        int n, promedio, acu = 0;
        int[] vNumeros = new int[10];

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());
            vNumeros[i] = n;
            acu += n;
        }

        promedio = acu / 10;

        for (int x = 0; x < 10; x++)
        {
            if (vNumeros[x] > promedio)
            {
                Console.WriteLine(vNumeros[x] + "es mayor al promedio.");
            }
        }
    }
}
