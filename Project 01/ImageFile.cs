using System;

namespace Project_01
{
    public class ImageFile(string name, int sizeKB, int width, int height) : FileSystemItem(name)
    {
        public int SizeKB { get; } = sizeKB;
        public int Width { get; } = width;
        public int Height { get; } = height;

        public override void Display(string indent, bool isLast)
        {
            Console.WriteLine($"{indent}{(isLast ? "└──" : "├──")} {Name} [圖片] ({SizeKB} KB, res: {Width}x{Height})");
        }

        public override double GetSize()
        {
            return SizeKB;
        }
    }
}