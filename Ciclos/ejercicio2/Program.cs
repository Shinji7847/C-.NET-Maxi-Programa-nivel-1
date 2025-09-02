namespace ejercicio2;
class Program
{
    //Hacer un programa que solicite el ingreso de 10 números y que muestre el mayor de ellos por pantalla. 
    //Solo se debe emitir UN valor por pantalla.

    static void Main(string[] args)
    {
        // int mayor = 0; Esto te limita a solo los numeros positivos!
        int n, mayor = 0; //Inicialización igual para dar a entender al compilador que habrá algo allí.

        for(int x = 0; x < 10; x++){
            Console.WriteLine("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());

            if(x == 0){
                // Marca la primer vuelta, donde se asigna el primer valor a mayor... 
                // Esto es para inicializarla con el primer valor y no en 0 en el ciclo
                mayor = n;
            }else{
                if(n > mayor)
                    mayor = n;
            } 
        }

        Console.WriteLine("El mayor valor es: " + mayor);
    }
}
