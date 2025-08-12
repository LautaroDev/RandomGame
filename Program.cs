using System;
using System.IO;



class Program
{
    static void Main(string[] args)
    {

        //ruta de la carpeta donde están los juegos que queremos agregar al Random
        string rutaJuegos = @"C:\JuegosRandom";

        //Verificación de la existencia de la carpeta
        if (!Directory.Exists(rutaJuegos))
        {
            Console.WriteLine("❌ LA CARPETA DE JUEGOS NO EXISTE, VERIFIQUE LA RUTA: " + rutaJuegos);
            return;
        }

        //lista de juegos 
        string[] juegos = Directory.GetFiles(rutaJuegos); //voy a poner los ejecutables, asi que uso GetFiles para archivos.

        //Verificar la existencia de los juegos

        if (juegos.Length == 0)
        {
            Console.WriteLine("☣️ No se encontraron juegos");
            return;
        }

        //random para elegir juegos
        Random random = new Random(); //genera el aleatorio
        int indice = random.Next(juegos.Length);


        //mostrar el resultado
        string juegoElegido = Path.GetFileNameWithoutExtension(juegos[indice]); //se muestra solo el nombre, no la ruta.
        Console.WriteLine("🎮El juego elegido es....  🎰." + juegoElegido);

      /*   Console.WriteLine("\n Presionar cualquier tecla para salir... " );
        Console.ReadKey(); */

    }
}
