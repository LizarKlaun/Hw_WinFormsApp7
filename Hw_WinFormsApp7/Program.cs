namespace sync_dz
{
    internal class Program
    {
        static int[] numbers = new int[1000];
        static ManualResetEvent ManualResetEvent = new ManualResetEvent(false);
        static Random r = new Random();
        static object locker = new object();

        static void Main(string[] args)
        {
            Thread generatorNumbers = new Thread(GenerateNumbers);
            generatorNumbers.Start();

            Thread maxNumber = new Thread(MaxNumber);
            maxNumber.Start();


            Thread minNumber = new Thread(MinNumber);
            minNumber.Start();

            Thread avgNumber = new Thread(FindAVG);
            avgNumber.Start();

            generatorNumbers.Join();
            maxNumber.Join();
            minNumber.Join();
            avgNumber.Join();

            Console.WriteLine("Analysis had been ended");
        }

        static void GenerateNumbers()
        {
            lock (locker)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = r.Next(0, 5001);
                    Console.WriteLine(numbers[i]);
                }
            }
            Console.WriteLine("Generation had been ended");
            ManualResetEvent.Set();
        }

        static void MaxNumber()
        {
            ManualResetEvent.WaitOne();
            int max = 0;

            foreach (int i in numbers)
            {
                if (i > max)
                {
                    max = i;
                }
            }

            Console.WriteLine($"Maximum : {max}");
        }

        static void MinNumber()
        {
            ManualResetEvent.WaitOne();
            int min = 5000;
            foreach (int i in numbers)
            {
                if (i > min)
                {
                    min = i;
                }
            }

            Console.WriteLine($"Minimum : {min}");
        }

        static void FindAVG()
        {
            ManualResetEvent.WaitOne();
            long sum = 0;
            foreach (int i in numbers)
            {
                sum += i;
            }
            double avg = (double)sum / numbers.Length;

            Console.WriteLine($"Avarage : {avg}");
        }

    }
}