using System;

namespace Project_01
{
    public class TextFile : FileSystemItem
    {
        public double SizeKB { get; }
        public string EncodingType { get; }

        public TextFile(string name, double sizeKB, string encodingType) : base(name)
        {
            SizeKB = sizeKB;
            EncodingType = encodingType;
        }

        public override void Display(string indent, bool isLast)
        {
            Console.WriteLine($"{indent}{(isLast ? "└──" : "├──")} {Name} [純文字檔] ({SizeKB} KB, enc: {EncodingType})");
        }

        public override double GetSize()
        {
            return SizeKB;
        }
    }
}