namespace ejercicio1;
class Program
{
    //Hacer un programa para ingresar 10 números. El mismo debe analizar y mostrar por pantalla cuántos de esos números son primos.

    static void Main(string[] args)
    {
        int n, contPrimo = 0;

        for (int x = 0; x < 10; x++)
        {
            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());

            int cont = 0;

            for (int y = 1; y <= n; y++)
            {
                if(n % y == 0)
                    cont++;
                
            }

            if(cont == 2)
                contPrimo++;
        }

        Console.WriteLine("Cantidad de números primos: " + contPrimo);
    }
}
