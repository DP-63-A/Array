namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int[] arr = new int[10];
            int numOfBig = 0;
            
            for (int i = 0; i <= arr.GetUpperBound(0); i++) {
                arr[i] = random.Next(1, 101);
            }

            Console.WriteLine("Вот оно какое, содержимое массива:\n");
            for (int i = 0; i <= arr.GetUpperBound(0); i++)
            {
                Console.WriteLine($" {arr[i]} ");
            }
            Console.WriteLine("\n\n");

            double arrAvg = arr.Average();
            Console.WriteLine("А вот среднее арифметическое по массиву:\n" + arrAvg + "\n\n");

            for (int i = 0; i <= arr.GetUpperBound(0); i++)
            {
                if (arr[i] > arrAvg)
                {
                    numOfBig++;
                }
            }
            Console.WriteLine(numOfBig + " чисел в массиве больше среднего арифметического по нему же\n\n");

            int[] arrBigNum = new int[numOfBig];
            int j = 0;

            Console.WriteLine("И вот так выглядит содержимое массива, где числа больше среднего арифметического из первого массива:\n");
            for (int i = 0; i <= arr.GetUpperBound(0); i++)
            {
                if (arr[i] > arrAvg)
                {
                    arrBigNum[j] = arr[i];
                    Console.WriteLine($" {arrBigNum[j]} ");
                }

            }

        }
    }
}
