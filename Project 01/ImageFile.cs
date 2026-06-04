using System.Xml.Linq;

namespace Project_01
{
    public class ImageFile : File
    {
        public int SizeKB { get; }

        public int Width { get; }

        public int Height { get; }

        public ImageFile(string name, int sizeKB, int width, int height) : base(name)
        {
            SizeKB = sizeKB;
            Width = width;
            Height = height;
        }

        public override double GetSize()
        {
            return SizeKB;
        }

        public override void Display(string indent, bool isLast)
        {
            BeginDisplay();

            Console.Write($"{indent}{(isLast ? "└──" : "├──")} " + $"{Name} [圖片] " + $"({SizeKB} KB, res: {Width}x{Height})");

            EndDisplay();
        }

        public override XElement ToXml()
        {
            return new XElement(Name.Replace(".", "_"), $"解析度: {Width}x{Height}, 大小: {SizeKB}KB");
        }

        public override FileSystemItem Clone()
        {
            return new ImageFile(Name, SizeKB, Width, Height)
            {
                IsCopied = true
            };
        }
    }
}