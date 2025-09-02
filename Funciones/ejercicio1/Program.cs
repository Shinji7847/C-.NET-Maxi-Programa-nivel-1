namespace ejercicio1;
class Program
{
    //1. Hacer una función llamada “producto” que reciba dos números enteros y que devuelva el producto de ambos. 
    //Luego hacer un programa que pida el precio de un artículo y la cantidad vendida y muestre por pantalla el monto total a pagar. 
    //Usar la función.

    static void Main(string[] args)
    {
        int precio = 0, cantidad = 0, h;

        Console.WriteLine("Ingrese el precio del articulo: ");
        precio = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese la cantidad vendida: ");
        cantidad = int.Parse(Console.ReadLine());

        h = producto(precio, cantidad);

        Console.WriteLine("El monto total a pagar es: " + h);
    }

    static int producto(int n1, int n2){
        int r;
        r = n1 * n2;
        return r;
    } 
}
