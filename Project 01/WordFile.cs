using System;

namespace Project_01
{
    public class WordFile(string name, int sizeKB, int pageCount) : FileSystemItem(name)
    {
        public int SizeKB { get; } = sizeKB;
        public int PageCount { get; } = pageCount;

        public override void Display(string indent, bool isLast)
        {
            Console.WriteLine($"{indent}{(isLast ? "└──" : "├──")} {Name} [Word 檔案] ({SizeKB} KB, pages: {PageCount})");
        }

        public override double GetSize()
        {
            return SizeKB;
        }
    }
}