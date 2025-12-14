using System;

class BubbleSortDemo
{
    static void BubbleSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    static void Main()
    {
        int[] numbers = { 5, 3, 8, 4, 2 };
        BubbleSort(numbers);

        Console.WriteLine("Bubble Sort:");
        foreach (int n in numbers)
            Console.Write(n + " ");
    }
}
