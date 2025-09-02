namespace ejercicio11;
class Program
{
    // Hacer un programa para ingresar 10 números y luego calcule y emita el mayor de los primos de la lista.
    // De no haber primos, emitir un cartel avisandolo.

    static void Main(string[] args)
    {
        int primo = 0; //variable Bandera
        int n;
        int maxPrimo = 0;

        for(int x = 0; x < 10; x++){
            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());
            int cont = 0;

            for(int y = 0; y <= n; y++){
                if(n % y == 0){
                    cont++;
                }
            }

            if(cont == 2){
                if(!primo){
                    maxPrimo = n;
                    primo = 1;
                }else if(n > maxPrimo){
                    maxPrimo = n;
                }
            }
        }

        Console.WriteLine("El máximo valor primo es: " + maxPrimo);
    }
}
