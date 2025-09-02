// See https://aka.ms/new-Console-template for more information
namespace ejercicio3;
class Program
{
    /*Una empresa comercializa 15 tipos de articulos y por cada venta realizada genera un registro con los siguientes datos:
    - Número de articulo
    - Cantidad vendida
    Puede haber varios registros para el mismo articulo y el último se indica con el número 0.
    Se pide determinar e informar:
    a) Número de articulo que más se vendió en total.
    b) Los números de articulos que no registraron ventas.
    c) Cuantas unidades se vendieron del número de articulo 10.
    */

    static void Main(string[] args)
    {
        int nroArticulo, cantidad;
        int[] totalCantidadVendida = new int[15];

         for (int x = 0; x < 15; x++)
        {
            totalCantidadVendida[x] = 0;
        }

        Console.WriteLine("Ingrese número de articulo: ");
        nroArticulo = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese cantidad vendida: ");
        cantidad = int.Parse(Console.ReadLine());

        while (nroArticulo != 0)
        {
            totalCantidadVendida[nroArticulo - 1] += cantidad;

            Console.WriteLine("Ingrese número de articulo: ");
            nroArticulo = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese cantidad vendida: ");
            cantidad = int.Parse(Console.ReadLine());
        }

        //a)
        int maxCantidad  = totalCantidadVendida[0];
        int nroMaximo = 1;

        for (int x = 0; x < 15; x++)
        {
            if(totalCantidadVendida[x] > maxCantidad){
                maxCantidad  = totalCantidadVendida[x];
                nroArticulo = x + 1;
            }
        }

        Console.WriteLine("El articulo que más se vendió fue " + nroArticulo + " y la cantidad fue " + maxCantidad);

        //b)
        for (int x = 0; x < 15; x++)
        {
            if(totalCantidadVendida[x] == 0){
                Console.WriteLine("El articulo " + (x + 1) + " no tuvo ventas");
            }
        }

        //c)
        Console.WriteLine("Del articulo nro 10 se vendieron " + totalCantidadVendida[9] + " unidades.");
    }
}

