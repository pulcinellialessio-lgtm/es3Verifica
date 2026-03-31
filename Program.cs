namespace es3Verifica
{
    internal class Program
    {
        static void pattern(string[,] M, int r)
        {
            string lettera;

            for (int i = 0; i < M.GetLength(1); i++)
            {
                lettera = M[r, i];

                for (int k = 0; k < M.GetLength(1); k++)
                {
                    if (lettera == M[r, k] && i != k)
                    {
                        Console.WriteLine("posizioni lettere uguali: " + i);
                    }
                }

            }

        }
        static void Main(string[] args)
        {
            string[,] M = { { "G", "A", "L", "E", "G" }, { "R", "O", "O", "R", "N" }, { "M", "E", "L", "E", "S" }, { "C", "I", "N", "I", "S" } };

            Console.WriteLine("Inserisci la riga");
            int r = Convert.ToInt32(Console.ReadLine());

            pattern(M, r);
        }
    }
}

