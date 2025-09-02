namespace ejercicio4;
class Program
{
    //Hacer un programa que solicite UN número 
    //y luego calcule y emita un cartel aclaratorio si el mismo es primo o no es primo.  
    //Nota: un numero es primo cuando es divisible únicamente por 1 y por sí mismo.

    static void Main(string[] args)
    {
        int n, cont = 0;

        Console.WriteLine("Ingrese un número: ");
        n = int.Parse(Console.ReadLine());

        for(int x = 1; x <= n; x++){
            if(n % x == 0){
                cont++;
            }
        }

        if(cont == 2)
            Console.WriteLine("El número es primo.");
        else
            Console.WriteLine("El número no es primo.");
        
    }
}
