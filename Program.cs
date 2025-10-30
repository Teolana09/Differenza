using System.Security.Cryptography;

namespace Differenza
{
    internal class Program
    {
        static int sommaQ(int a, int b)
        {
            int somma = 0;  
            for (int i = a; i <= b; i++)
            {
                somma = somma + (i*i);

            }
            return somma;

        }
        static int qSomma(int a, int b)
        {
            int somma = 0;

            for (int i = a; i <= b; ++i)
            {
                somma = somma + i;
               

            }
            return somma * somma;


        }
        static int diff ( int a, int b) 
        {
            int diff = 0;

            diff = qSomma( a, b)- sommaQ( a, b);
            return diff;
        }

            
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci a ");
            int a = Convert.ToInt32 (Console.ReadLine());
            Console.WriteLine("inserisci b ");
            int b = Convert.ToInt32 (Console.ReadLine());

            int risult = qSomma(a, b);

            int risultb = sommaQ(a, b);

            int Diff = diff(a, b);

            Console.WriteLine("La somma dei quadrati dei numeri tra A e B e' " + risultb);

            Console.WriteLine("il quadrato della somma degli stessi numeri e' " + risult);

            Console.WriteLine("la tua differenza e' " + Diff);
        }
    }
}
