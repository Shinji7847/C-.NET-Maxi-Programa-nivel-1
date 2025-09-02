namespace ejercicio2;
class Program
{
    //2. Hacer una función llamada “par” que reciba un número entero y devuelva 1 si es par o cero si no lo es. 
    //Hacer un programa para ingresar 20 números y mostrar por pantalla cuántos son pares.

    static void Main(string[] args)
    {
        int a = 0, h, contPar = 0;

        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine("Ingrese un número: ");
            a = int.Parse(Console.ReadLine());

            h = par(a);

            if (h == 1)
            {
                contPar++;
            }
        }

        Console.WriteLine(contPar + " de los números son pares.");
    }

    static int par(int n1){
        int r;
        r = n1 % 2;

        if (r == 0)
        {
            return 1;
        }else
        {
            return 0;
        }
    } 
}
