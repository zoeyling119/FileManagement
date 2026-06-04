using System.Xml.Linq;

namespace Project_01
{
    public class WordFile : File
    {
        public int SizeKB { get; }

        public int PageCount { get; }

        public WordFile(string name, int sizeKB, int pageCount) : base(name)
        {
            SizeKB = sizeKB;
            PageCount = pageCount;
        }

        public override double GetSize()
        {
            return SizeKB;
        }

        public override void Display(string indent, bool isLast)
        {
            BeginDisplay();

            Console.Write($"{indent}{(isLast ? "└──" : "├──")} " + $"{Name} [Word 檔案] " + $"({SizeKB} KB, pages: {PageCount})");

            EndDisplay();
        }

        public override XElement ToXml()
        {
            return new XElement(Name.Replace(".", "_"), $"頁數: {PageCount}, 大小: {SizeKB}KB");
        }

        public override FileSystemItem Clone()
        {
            return new WordFile(Name, SizeKB, PageCount)
            {
                IsCopied = true
            };
        }
    }
}