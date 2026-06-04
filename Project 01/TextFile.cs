using System.Xml.Linq;

namespace Project_01
{
    public class TextFile : File
    {
        public double SizeKB { get; }

        public string EncodingType { get; }

        public TextFile(string name, double sizeKB, string encodingType) : base(name)
        {
            SizeKB = sizeKB;
            EncodingType = encodingType;
        }

        public override double GetSize()
        {
            return SizeKB;
        }

        public override void Display(string indent, bool isLast)
        {
            BeginDisplay();

            Console.Write($"{indent}{(isLast ? "└──" : "├──")} " + $"{Name} [純文字檔] " + $"({SizeKB} KB, enc: {EncodingType})");

            EndDisplay();
        }

        public override XElement ToXml()
        {
            return new XElement(Name.Replace(".", "_"), $"編碼: {EncodingType}, 大小: {SizeKB}KB");
        }

        public override FileSystemItem Clone()
        {
            return new TextFile(Name, SizeKB, EncodingType)
            {
                IsCopied = true
            };
        }
    }
}