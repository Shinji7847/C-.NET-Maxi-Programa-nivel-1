namespace ejercicio2;
class Program
{
    //3. Hacer una función llamada “primo” que reciba un número entero y devuelva 1 si el número es primo o cero si no lo es. 
    //Hacer un programa para ingresar números. El lote corta cuando se ingresa un número cero. 
    //Informar el promedio teniendo en cuenta sólo los números primos.

    static void Main(string[] args){
        int a, acu = 0, cont = 0, promedio;

        Console.WriteLine("Ingrese un número: ");
        a = int.Parse(Console.ReadLine());

        while (a != 0)
        {
            int h;

            h = primo(a);

            if (h == 1){
                acu += a;
                cont++;
            }

            Console.WriteLine("Ingrese un número: ");
            a = int.Parse(Console.ReadLine());
        }

        promedio = acu / cont;

        Console.WriteLine("El promedio entre los números ser primos ingresados es: " + promedio);
    }

    static int primo(int n){
        int cont = 0;

        for (int i = 1; i < n; i++)
        {
            if(n % i == 0){
                cont++;
            }
        }

        if (cont == 2){
            return 1; 
        }else{
            return 0;
        }
    }
}
