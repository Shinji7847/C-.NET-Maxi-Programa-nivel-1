namespace ejercicio3;
class Program
{
    //Hacer un programa que solicite 20 edades y luego calcule el promedio de edad de aquellas personas mayores a 18 años.

    static void Main(string[] args)
    {
        int acum = 0;
        int cont = 0;
        int edad, promedio;

        for(int x = 0; x < 20; x++){
            Console.WriteLine("Ingrese la edad: ");
            edad = int.Parse(Console.ReadLine());

            if(edad > 18){
                cont++;
                acum += edad;
            }
        }

        promedio = acum / cont;

        Console.WriteLine("El promedio de las edades mayores a 18 es: " + promedio);
    }
}
