using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csudh
{
    public class Program
    {
        public static List<Domain> domains = new List<Domain>();

        public static string fejLec="";

        //2. feladat
        public static void AdatBeolvasas()
        {
            StreamReader reader = new StreamReader("csudh.txt");
            fejLec = reader.ReadLine();
            while (!reader.EndOfStream)
            {
                string[] mezok=reader.ReadLine().Split(';');
                domains.Add(new Domain { DomainName = mezok[0], IpAddress = mezok[1] });
            }
            reader.Close();
        }
        static void Main(string[] args)
        {
            AdatBeolvasas();
            Console.WriteLine("3. feladat:");
            foreach (Domain domain in domains)
            {
                Console.WriteLine(domain);
            }
            Console.WriteLine($"Domainek száma:{domains.Count}");
            //5. feladat
            Console.WriteLine("Az első domain felépítése:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"\t{i+1}. Szint:{domains[0].Domelyn(i+1)}");
            }
            Console.ReadKey();
        }
    }
}
