namespace ejercicio5;
class Program
{
    // Hacer un programa que solicite 20 números y luego emitir por pantalla el máximo de los números pares y el mínimo de los números impares.

    static void Main(string[] args)
    {
        int modulo, n, mayor = 0, menor = 0;

        for(int x = 0; x < 20; x++){
            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());

            modulo = n % 2;

            if(modulo == 0){
                if(mayor != 0){
                    if(n > mayor){
                        mayor = n;
                    }
                }else{
                    mayor = n;
                }
            }else{
                if(menor != 0){
                    if(n < menor){
                        menor = n;
                    }
                }else{
                    menor = n;
                }
            }
        }

        Console.WriteLine("El mayor valor entre los números pares es: " + mayor + ". El menor valor entre los números impares es: " + menor);
    }
}
