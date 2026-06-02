using System;

namespace Project_01
{
    public class Directory : FileSystemItem
    {
        private readonly List<FileSystemItem> _children = new List<FileSystemItem>();

        public Directory(string name) : base(name) { }

        public void Add(FileSystemItem item)
        {
            _children.Add(item);
        }

        public override void Display(string indent, bool isLast)
        {
            Console.WriteLine($"{indent}{(isLast ? "└──" : "├──")} {Name} [目錄] ({GetSize()} KB)");

            string childIndent = indent + (isLast ? "    " : "│   ");

            for (int i = 0; i < _children.Count; i++)
            {
                bool childIsLast = i == _children.Count - 1;

                _children[i].Display(childIndent, childIsLast);
            }
        }

        public void DisplayRoot()
        {
            Console.WriteLine($"{Name} ({GetSize()}KB)");

            for (int i = 0; i < _children.Count; i++)
            {
                bool isLast = i == _children.Count - 1;

                _children[i].Display("", isLast);
            }
        }

        public override double GetSize()
        {
            double total = 0;

            foreach (var item in _children)
            {
                total += item.GetSize();
            }

            return total;
        }
    }
}