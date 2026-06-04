namespace Project_01
{
    public abstract class File : FileSystemItem
    {
        protected File(string name) : base(name) { }

        public override List<string> SearchByExtension(string extension, string currentPath)
        {
            ProcessLogger.Log($"掃描檔案：{Name}");

            List<string> result = new();

            if (Path.GetExtension(Name).Equals(extension, StringComparison.OrdinalIgnoreCase))
            {
                ProcessLogger.Log($"[符合] {Name}");

                result.Add($"{currentPath}/{Name}");
            }

            return result;
        }

        public override double CalculateTotalSize(bool showLog = true)
        {
            if (showLog)
            {
                ProcessLogger.Log($"[計算容量] 掃描檔案：{Name}");
            }

            return GetSize();
        }

        protected void BeginDisplay()
        {
            if (IsCopied)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
        }

        protected void EndDisplay()
        {
            DisplayTags();

            Console.WriteLine();

            Console.ResetColor();
        }
    }
}