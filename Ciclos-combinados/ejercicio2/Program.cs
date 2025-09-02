namespace ejercicio2;
class Program
{
    //Se dispone de una lista de 5 listas de números enteros separados entre ellos por ceros. Se pide determinar e informar:

    // -- El número de grupo con mayor porcentaje de números impares respecto al total de números que forman el grupo.  
    // -- Informar cuántos grupos están formados por todos números ordenados de mayor a menor.

    static void Main(string[] args)
    {
        int n, contNumeros, contImpar, grupoImparMax = 0, min, contOrdenados = 0; 
        double porcentajeImpar, maxPorcentaje = -1;
        bool banderaOrdenados;

        for (int x = 0; x < 5; x++)     
        {
            contNumeros = 0;
            contImpar = 0; 
            banderaOrdenados = true;

            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());
            min = n;

            while(n != 0)
            {
                contNumeros++;

                if(n % 2 != 0)
                    contImpar++;
                
                //¿grupos ordenados?
                if(n <= min)
                    min = n;
                else
                    banderaOrdenados = false;
                
                Console.WriteLine("Ingrese un número: ");
                n = int.Parse(Console.ReadLine());
            }

            porcentajeImpar = contImpar * 100 / contNumeros;

             if(porcentajeImpar > maxPorcentaje){
                maxPorcentaje = porcentajeImpar;
                grupoImparMax = x + 1;
            }

            //¿grupos ordenados?
            if(banderaOrdenados)
                contOrdenados++;

        }

        Console.WriteLine("El porcentaje mayor de impares es: " + maxPorcentaje + " y el grupo de este es: " + grupoImparMax);
        Console.WriteLine("La cantidad de grupos con números ordenados es: " + contOrdenados);
    }
}
