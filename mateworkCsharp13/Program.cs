namespace mateworkCsharp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 10, 20, 30, 40, 50 };
            string[] names = { "Giorgi", "Nino", "Luka", "Ana" };

            Console.WriteLine("Numbers reversed:");
            ArrayHelper.PrintReverse(numbers);
            Console.WriteLine("Names reversed:");
            ArrayHelper.PrintReverse(names);

            Console.WriteLine();
            Console.WriteLine("First number: " + ArrayHelper.GetFirstElement(numbers));
            Console.WriteLine("Last number: " + ArrayHelper.GetLastElement(numbers));
            Console.WriteLine("First name: " + ArrayHelper.GetFirstElement(names));
            Console.WriteLine("Last name: " + ArrayHelper.GetLastElement(names));

            Console.WriteLine();
            Console.WriteLine("Numbers contain 30: " + ArrayHelper.ContainsElement(numbers, 30));
            Console.WriteLine("Numbers contain 99: " + ArrayHelper.ContainsElement(numbers, 99));
            Console.WriteLine("Names contain Nino: " + ArrayHelper.ContainsElement(names, "Nino"));

            Console.WriteLine();
            Console.WriteLine("Numbers count: " + ArrayHelper.CountElements(numbers));
            Console.WriteLine("Names count: " + ArrayHelper.CountElements(names));

            Console.WriteLine();
            Console.WriteLine("Index of 40: " + ArrayHelper.FindIndex(numbers, 40));
            Console.WriteLine("Index of 99: " + ArrayHelper.FindIndex(numbers, 99));
            Console.WriteLine("Index of Luka: " + ArrayHelper.FindIndex(names, "Luka"));

            Console.WriteLine();
            Console.WriteLine("Before swap:");
            ArrayHelper.PrintReverse(numbers);
            ArrayHelper.Swap(numbers, 0, 4);
            Console.WriteLine("After swapping index 0 and 4 (printed reversed):");
            ArrayHelper.PrintReverse(numbers);
        }
    }
}
