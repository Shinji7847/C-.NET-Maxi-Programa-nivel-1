namespace ejercicio2;
class Program
{
    static void Main(string[] args)
    {
        //Un importante negocio de desinfectante líquido realiza descuentos dependiendo de la cantidad de litros vendidos 
        //según la siguiente escala:

        // - Si vende menos de 100 litros, no hay descuento.
        // - Si vende entre 101 y 300 litros, el descuento es del 10%.
        // - Si vende entre 301 y 500 litros, el descuento es del 15%.
        // - Finalmente, si la venta es de más de 500 litros, el descuento es del 25%.
        // Hacer un programa que solicite el ingreso del importe total de la venta 
        // y la cantidad de litros vendidos y calcule y emita el importe con el descuento aplicado.

        int litrosVendidos;
        float importeTotal, importeFinal;

        Console.WriteLine("Ingrese el importe total de venta: ");
        importeTotal = float.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese la cantidad de litros vendidos: ");
        litrosVendidos = int.Parse(Console.ReadLine());

        if(litrosVendidos > 100){
            if(litrosVendidos > 100 && litrosVendidos < 301){
                importeFinal = importeTotal * 0.90F;
            }else if(litrosVendidos > 300 && litrosVendidos < 501){
                importeFinal = importeTotal * 0.85F;
            }else{
                importeFinal = importeTotal * 0.75F;
            }
        }else{
            importeFinal = importeTotal;
        }

        Console.WriteLine("El importe final calculado es: $" + importeFinal);
    }
}
