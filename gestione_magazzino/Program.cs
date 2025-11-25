using System.Runtime.InteropServices;

namespace gestione_magazzino
{
    internal class Program
    {
        //funzione datiProdotti
        static void datiProdotti(string[] nome, int[] quantita, double[] prezzo)
        {
            for (int i = 0; i < nome.Length; i++)
            {
                nome[i] = Console.ReadLine();
            }
            for (int i = 0; i < quantita.Length; i++)
            {
                quantita[i] = Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < prezzo.Length; i++)
            {
                prezzo[i] = Convert.ToDouble(Console.ReadLine());
            }

        }

        //funzione valoreTot
        static double ValoreTot(int[] quantita, double[] prezzo)
        {
            double valTot = 0;

            for (int i = 0; i < quantita.Length; i++)
            {
                for (int j = 0; j < prezzo.Length; j++)
                {
                    valTot = valTot + (quantita[i] * prezzo[j]);
                }
            }
            return valTot;
        }

        //funzione stampare

        static void Main(string[] args)
        {
             
        }
    }
}
