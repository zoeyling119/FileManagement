using System.Xml.Linq;

namespace Project_01
{
    public abstract class FileSystemItem
    {
        public string Name { get; set; }

        public bool IsCopied { get; set; } = false;

        public List<TagType> Tags { get; } = new();

        protected FileSystemItem(string name)
        {
            Name = name;
        }

        public abstract double GetSize();

        public virtual double CalculateTotalSize(bool showLog = true)
        {
            return GetSize();
        }

        public abstract void Display(string indent, bool isLast);

        public abstract List<string> SearchByExtension(string extension, string currentPath);

        public abstract XElement ToXml();

        public abstract FileSystemItem Clone();

        public void AddTag(TagType tag)
        {
            if (!Tags.Contains(tag))
            {
                Tags.Add(tag);
            }
        }

        protected void DisplayTags()
        {
            foreach (var tag in Tags)
            {
                Console.Write(" ");

                switch (tag)
                {
                    case TagType.Personal:
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write("[Personal]");
                        break;

                    case TagType.Work:
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("[Work]");
                        break;

                    case TagType.Urgent:
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("[Urgent]");
                        break;
                }

                Console.ResetColor();
            }
        }

        public void ClearTags()
        {
            Tags.Clear();
        }
    }
}