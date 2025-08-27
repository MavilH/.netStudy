namespace SortInArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rand = new Random();
            var arr = new int[10];
            for(int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next() % 1000;
            }
            Console.Write("Your arr before sort process: ");
            foreach(int num in arr)
            {
                Console.Write($"\t{num}");
            }

            arr = InsertionSort(arr);
            Console.Write("\nYour arr after sort process:");
            foreach (int num in arr)
            {
                Console.Write($"\t{num}");
            }
        }
        static int[] SelectionSort(int[] arr)
        {
            //SELECTION SORT
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] < arr[j])
                    {
                        int tmp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = tmp;
                    }
                }
            }
            return arr;
        }

        static int[] InsertionSort(int[] arr)
        {
            //SELECTION SORT
            for (int i = 1; i < arr.Length ; i++)
            {
                int j;
                int key = arr[i];
                for (j = i - 1; j >= 0 && arr[j] > key; j--)
                {   
                        arr[j + 1] = arr[j];
                }
                arr[j + 1] = key;
            }
            return arr;
        }
    }
}
