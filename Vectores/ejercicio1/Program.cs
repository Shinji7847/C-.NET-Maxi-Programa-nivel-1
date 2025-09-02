namespace ejercicio1;
class Program
{
    static void Main(string[] args)
    {
        int[] vNumeros = new int[10];
        int n = 0, maximo = 0, posicion = 0, bandera = 0;

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());

            vNumeros[i] = n;
        }

        for (int i = 0; i < 10; i++)
        {
            if(bandera == 0){
                maximo = vNumeros[i];
                posicion = i + 1;
                bandera = 1;
            }else if(maximo < vNumeros[i])
            {
                maximo = vNumeros[i];
                posicion = i + 1;
            }
        }

        Console.WriteLine("El máximo valor es " + maximo + " y su posición es " + posicion);
    }
}
