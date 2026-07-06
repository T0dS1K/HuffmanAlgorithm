namespace HuffmanAlgorithm;

class Program
{
    static void Main()
    {
        var text = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyzАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя 0123456789.,!?-()";

        var huffman = new HuffmanTree(text);
        var encodedNew = huffman.Encoding(text);
        var decodedNew = huffman.Decoding(encodedNew);

        Console.ForegroundColor = ConsoleColor.White;
        PrintSeparator("CURRENT");
        Console.WriteLine(text);

        Console.ForegroundColor = ConsoleColor.Blue;
        PrintSeparator("ENCODED");

        for (int i = 0; i < encodedNew.Length; ++i)
        {
            Console.Write(encodedNew[i] ? '1' : '0');
            if (i % 8 == 7) Console.Write(" ");
        }

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Red;
        PrintSeparator("DECODED");
        Console.WriteLine(decodedNew);
    }

    private static void PrintSeparator(string title) =>
        Console.WriteLine($"\n═══ {title} {new string('═', 32)}");
}