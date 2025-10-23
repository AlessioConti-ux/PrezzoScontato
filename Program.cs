using System.Security.Cryptography.X509Certificates;

namespace PrezzoScontato
{
    internal class Program
    {

        static double sconto( string c , double p) {

            double s = 0;

            if (c == "elettronica")
            {

                s = (p * 15) / 100 ;

            }
            else if (c == "abbigliamento")
            {

                s = (p * 10) / 100;

            }
            else {

                s = 0;

            }

                return s;
        }

        static double prezzoScontato( string c, double p) {

            p = p - sconto( c, p );

            return p;
        }

        static void Main(string[] args)
        {

            string c;
            double p = 0;
           


            Console.WriteLine("Dimmi la categoria");
            c = Console.ReadLine();

            Console.WriteLine("Dimmi il prezzo");
            p = Convert.ToInt32( Console.ReadLine() );

            double pF = prezzoScontato(c, p);

            Console.WriteLine("Il prezzo finale e: " + pF);

        }
    }
}
