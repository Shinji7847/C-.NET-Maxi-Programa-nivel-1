namespace ejercicio3_Casa_Videojuegos;
class Program
{
    static void Main(string[] args)
    {
        // Una casa de video juegos otorga un descuento dependiendo del importe de la compra realizada según los siguientes valores:
        // - Si el importe es menor a ARS 1000, no hay descuento.
        // - Si el importe es ARS 1000 o más pero menor a ARS 5000, aplica un descuento del 10%.
        // - Si el importe es ARS 5000 o más, aplica un descuento del 18%.

     float importeCompra;
     float importeFinal;

     //Se puede reutilizar una variable "importe", donde después del cálculo se le asigna a la misma variable

        Console.WriteLine("Por favor, ingrese el importe de compra: ");
        importeCompra = float.Parse(Console.ReadLine());

        if(importeCompra >= 5000){
            importeFinal = importeCompra * 0.82F; //F determina que este no es un valor double, sino float
            Console.WriteLine("Aplica un 18% de descuento. El importe final es: $" + importeFinal);
        }else if(importeCompra >= 1000){
            importeFinal = importeCompra * 0.90F;
            Console.WriteLine("Aplica un 10% de descuento. El importe final es: $" + importeFinal);
        }else
            Console.WriteLine("No aplica descuento. El importe final es: $" + importeCompra);
    }
}
