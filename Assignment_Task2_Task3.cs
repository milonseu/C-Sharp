using System;

class Program
{
    static void Main()
    {
        // -------------------------------
        // Task 2: Integer array of size 5 (input from user)
        // -------------------------------
        int[] numbers = new int[5];

        Console.WriteLine("=== Task 2: Enter 5 numbers ===");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write("Number " + (i + 1) + ": ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nYou entered:");
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine("\n");

        // -------------------------------
        // Task 3: Integer array of size 3 (random numbers)
        // -------------------------------
        Random rand = new Random();
        int[] arr = new int[3];

        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 100); // 1 থেকে 100 এর মধ্যে random number
        }

        Console.WriteLine("=== Task 3: Random Numbers ===");
        Console.WriteLine(arr[0] + ", " + arr[1] + ", " + arr[2]);

        // a) Find Largest using if-else
        int largest = arr[0];
        if (arr[1] > largest)
        {
            largest = arr[1];
        }
        if (arr[2] > largest)
        {
            largest = arr[2];
        }
        Console.WriteLine("Largest Number: " + largest);

        // b) Find Smallest using Switch
        int smallest = arr[0];
        switch (true)
        {
            case true when arr[1] < smallest:
                smallest = arr[1];
                break;
            case true when arr[2] < smallest:
                smallest = arr[2];
                break;
        }
        Console.WriteLine("Smallest Number: " + smallest);
    }
}
