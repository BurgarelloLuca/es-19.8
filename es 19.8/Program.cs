namespace es_19._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<float> voti = new List <float>();
            string voto;
            do
            {
                Console.WriteLine("inserisci un voto");
                voto = Console.ReadLine();
                if (voto != "")
                {
                    voti.Add(int.Parse(voto));
                }
            } while (voto != "");
            float media = voti.Average();
            Console.WriteLine("{0}",media);
            int Count = 0;
            foreach (int v in voti)
            {
                if (v < media)
                {
                    Count++;
                }
            }
            Console.WriteLine("i voti sotto la media sono {0}", Count);
        }
    }
}
