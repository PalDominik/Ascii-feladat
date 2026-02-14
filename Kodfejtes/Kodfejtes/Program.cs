using System.Text;

namespace Kodfejtes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kérlek adj meg egy üzenetet.: ");
            string Beker = Console.ReadLine();
            byte[] kodTabla = Encoding.ASCII.GetBytes(Beker);
            for (int i = 0; i < kodTabla.Length; i++)
            {
                Console.WriteLine(kodTabla[i]);
            }
            for (int i = 0; i < Beker.Length; i++)
            {
                kodTabla[i] += 2;
            }
            Console.WriteLine("-----------");
            for (int i = 0; i < kodTabla.Length; i++)
            {
                Console.WriteLine(kodTabla[i]);
            }
            for (int i = kodTabla.Length-1; i >= 0; i--)
            {
                kodTabla[i] -= 2;
            }
            Console.WriteLine("Titkos üzenet száll a széllel:");
            string decoded = Encoding.ASCII.GetString(kodTabla);
            Console.WriteLine(decoded);


        }
    }
}
