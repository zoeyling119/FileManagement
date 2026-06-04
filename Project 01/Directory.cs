using System.Xml.Linq;

namespace Project_01
{
    public class Directory : FileSystemItem
    {
        private readonly List<FileSystemItem> _children = new List<FileSystemItem>();
        public IReadOnlyList<FileSystemItem> Children => _children;

        public Directory(string name) : base(name) { }

        public void Add(FileSystemItem item)
        {
            _children.Add(item);
        }

        public void Remove(FileSystemItem item)
        {
            _children.Remove(item);
        }

        public override void Display(string indent, bool isLast)
        {
            if (IsCopied)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            Console.Write($"{indent}{(isLast ? "└──" : "├──")} {Name} [目錄]");

            DisplayTags();

            Console.WriteLine();

            Console.ResetColor();

            string childIndent = indent + (isLast ? "    " : "│   ");

            for (int i = 0; i < _children.Count; i++)
            {
                _children[i].Display(childIndent, i == _children.Count - 1);
            }
        }

        public void DisplayRoot()
        {
            Console.WriteLine(Name);

            for (int i = 0; i < _children.Count; i++)
            {
                bool isLast = i == _children.Count - 1;

                _children[i].Display("", isLast);
            }
        }

        public override double GetSize()
        {
            return 0;
        }

        public override double CalculateTotalSize(bool showLog = true)
        {
            if (showLog)
            {
                ProcessLogger.Log($"[計算容量] 搜尋目錄：{Name}");
            }


            return _children.Sum(x => x.CalculateTotalSize());
        }

        public override List<string> SearchByExtension(string extension, string currentPath)
        {
            ProcessLogger.Log($"搜尋目錄：{Name}");

            List<string> result = [];

            string path = $"{currentPath}/{Name}";

            foreach (var item in _children)
            {
                result.AddRange(item.SearchByExtension(extension, path));
            }

            return result;
        }

        public override XElement ToXml()
        {
            XElement element = new XElement(XmlSafeName(Name));

            foreach (var item in _children)
            {
                element.Add(item.ToXml());
            }

            return element;
        }

        private static string XmlSafeName(string name)
        {
            string result = name
                .Replace(" ", "_")
                .Replace("(", "")
                .Replace(")", "")
                .Replace(".", "_")
                .Replace("-", "_");

            result = new string(result.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());

            if (!char.IsLetter(result[0]) && result[0] != '_')
            {
                result = "_" + result;
            }

            return result;
        }

        public override FileSystemItem Clone()
        {
            var copy = new Directory(Name);

            copy.IsCopied = true;

            foreach (var child in _children)
            {
                copy.Add(child.Clone());
            }

            return copy;
        }
    }
}