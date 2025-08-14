
     public class Carga
    {
        public static void Cargando()
        {
            Console.Write("volviendo al menu");

            for (int i = 0; i < 5; i++)
            {
                Console.Write(".");
                Thread.Sleep(300);

            }
            Console.Clear();
        }

    }
