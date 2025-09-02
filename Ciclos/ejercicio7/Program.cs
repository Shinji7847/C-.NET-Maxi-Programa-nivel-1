namespace ejercicio7;
class Program
{
    // Hacer un programa que solicite 10 números y luego muestre por pantalla el máximo de ellos y la posición en que fue ingresado.

    static void Main(string[] args)
    {
        int n, maximo = 0, posicion = 0;

        for(int x = 0; x < 10; x++){
            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());

            if(x == 0){
                maximo = n;
                posicion = 1;
            }else if(n > maximo){
                maximo = n;
                posicion = (x + 1);
            }
        }

        Console.WriteLine("El máximo valor es: " + maximo + ". Y su posición fue: " + posicion);
    }
}
