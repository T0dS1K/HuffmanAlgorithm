namespace HuffmanAlgorithm
{
    public record HuffmanNode
    {
        public char Symbol { get; init; }
        public int Frequency { get; init; }
        public HuffmanNode Left { get; init; } = null!;
        public HuffmanNode Right { get; init; } = null!;

        public bool IsLeaf => Left is null && Right is null;
    }
}