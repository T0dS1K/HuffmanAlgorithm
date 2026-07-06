using System.Collections;
using System.Text;

namespace HuffmanAlgorithm;

public class HuffmanTree
{
    private readonly HuffmanNode _root;
    private readonly Dictionary<char, string> _codeTable = [];

    public HuffmanTree(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("String is null or empty");

        var frequencies = new Dictionary<char, int>();
        var priorityQueue = new PriorityQueue<HuffmanNode, int>();

        foreach (var @char in text)
        {
            frequencies.TryGetValue(@char, out var count);
            frequencies[@char] = ++count;
        }

        foreach (var item in frequencies)
        {
            var node = new HuffmanNode
            {
                Symbol = item.Key,
                Frequency = item.Value
            };

            priorityQueue.Enqueue(node, node.Frequency);
        }

        if (frequencies.Count == 1)
        {
            var left = priorityQueue.Dequeue();

            _root = new HuffmanNode
            {
                Left = left,
                Frequency = left.Frequency
            };
        }
        else
        {
            while (priorityQueue.Count > 1)
            {
                var left = priorityQueue.Dequeue();
                var right = priorityQueue.Dequeue();

                var node = new HuffmanNode
                {
                    Left = left,
                    Right = right,
                    Frequency = left.Frequency + right.Frequency
                };

                priorityQueue.Enqueue(node, node.Frequency);
            }

            _root = priorityQueue.Dequeue();
        }

        GenerateCodes(_root, string.Empty);
    }

    private void GenerateCodes(HuffmanNode node, string currentCode)
    {
        if (node is null) return;

        if (node.IsLeaf)
        {
            _codeTable[node.Symbol] = currentCode;
            return;
        }

        GenerateCodes(node.Left, currentCode + '0');
        GenerateCodes(node.Right, currentCode + '1');
    }

    public BitArray Encoding(string text)
    {
        int i = 0;
        int totalBits = 0;

        foreach (var @char in text)
        {
            totalBits += _codeTable[@char].Length;
        }

        BitArray bits = new(totalBits);

        foreach (var @char in text)
        {
            foreach (var bit in _codeTable[@char])
            {
                if (bit == '1') bits[i] = true;
                i++;
            }
        }

        return bits;
    }

    public string Decoding(BitArray bits)
    {
        var copyRoot = _root;
        var sb = new StringBuilder();

        foreach (bool bit in bits)
        {
            copyRoot = bit ? copyRoot.Right : copyRoot.Left;

            if (copyRoot.IsLeaf)
            {
                sb.Append(copyRoot.Symbol);
                copyRoot = _root;
            }
        }

        return sb.ToString();
    }
}