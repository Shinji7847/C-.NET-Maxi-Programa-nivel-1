namespace ejercicio3;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Esto es manipulación de una cadena de caracteres, vector de char");

        char l;
        char letra1 = 'a';
        char letra2 = 'i';
        char[] vector = new char[20];

        for (int x = 0; x < 20; x++)
        {
            Console.WriteLine("Ingrese la frase, La mar estaba serena, una letra o espacio a la vez: ");
            l = char.Parse(Console.ReadLine());
            vector[x] = l;
        }

        for (int x = 0; x < 20; x++)
        {
            if (vector[x] == letra1)
            {
                vector[x] = letra2;
            }
        }

        for (int x = 0; x < 20; x++)
        {
            Console.WriteLine(vector[x]);
        }
    }
}
