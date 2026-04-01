namespace C__Homework12_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter file path: ");
            string path = Console.ReadLine();

            string text = File.ReadAllText(path);

            Console.WriteLine("\nOriginal text:");
            Console.WriteLine(text);

            string reversed = "";

            for (int i = text.Length - 1; i >= 0; i--)
            {
                reversed += text[i];
            }

            Console.WriteLine("\nReversed text:");
            Console.WriteLine(reversed);

            string newPath = path + "_reversed.txt";
            File.WriteAllText(newPath, reversed);

            Console.WriteLine("\nSaved to: " + newPath);
        }
    }
}
