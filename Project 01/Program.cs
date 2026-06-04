namespace Project_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== 實作功能一：目錄結構呈現 =====");
            Console.WriteLine();

            Directory root = new("我的根目錄 (Root)");

            Directory projectDocs = new("專案文件 (Project_Docs)");

            projectDocs.Add(new WordFile("需求規格書.docx", 500, 35));

            WordFile apiDoc = new WordFile("API介面定義.docx", 120, 12);
            projectDocs.Add(apiDoc);

            projectDocs.Add(new ImageFile("系統架構圖.png", 2048, 1920, 1080));

            Directory personalNotes = new("個人筆記 (Personal_Notes)");

            personalNotes.Add(new TextFile("待辦清單.txt", 1, "UTF-8"));

            Directory archive2025 = new("2025備份 (Archive_2025)");

            WordFile meetingDoc = new WordFile("會議記錄.docx", 200, 5);
            archive2025.Add(meetingDoc);

            personalNotes.Add(archive2025);

            root.Add(projectDocs);
            root.Add(personalNotes);

            root.Add(new TextFile("README.txt", 0.5, "ASCII"));

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("檔案階層 (Composite)");
            Console.WriteLine();

            root.DisplayRoot();

            Console.WriteLine();
            Console.WriteLine("===== 實作功能二：核心邏輯 =====");
            Console.WriteLine();
            Console.WriteLine("----- 1.遞迴計算總容量 -----");
            Console.WriteLine();

            Console.WriteLine($"根目錄總容量：{root.CalculateTotalSize():N1} KB");

            Console.WriteLine($"專案文件總容量：{projectDocs.CalculateTotalSize():N1} KB");

            Console.WriteLine($"個人筆記總容量：{personalNotes.CalculateTotalSize():N1} KB");

            Console.WriteLine($"2025備份總容量：{archive2025.CalculateTotalSize():N1} KB");

            Console.WriteLine();
            Console.WriteLine("----- 2.副檔名搜尋功能 -----");
            Console.WriteLine();

            var docFiles = root.SearchByExtension(".docx", "");

            Console.WriteLine();
            foreach (var file in docFiles)
            {
                Console.WriteLine(file);
            }

            Console.WriteLine();
            Console.WriteLine("----- 3.XML 結構輸出 -----");
            Console.WriteLine();

            var xml = root.ToXml();
            Console.WriteLine(xml);

            Console.WriteLine();
            Console.WriteLine("===== 實作功能三：功能進度追蹤 =====");
            Console.WriteLine();

            var result = root.SearchByExtension(".docx", "");

            Console.WriteLine();
            Console.WriteLine("搜尋結果");

            foreach (var file in result)
            {
                Console.WriteLine(file);
            }

            Console.WriteLine();

            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"[找到 {result.Count} 項]");
            Console.ResetColor();
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("===== 實作功能四：進階功能  =====");
            Console.WriteLine();
            Console.WriteLine("----- 1.排序功能： 可按 名稱、大小、副檔名 進行升冪或降冪排序 -----");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine();
            Console.WriteLine("** 按名稱進行升冪或降冪排序 **");
            Console.WriteLine();

            ISortStrategy sortName = new SortByNameStrategy();

            Console.WriteLine("* 升冪排序：");
            var sortNameAsc = sortName.Sort(projectDocs.Children, true);

            foreach (var item in sortNameAsc)
            {
                Console.WriteLine(item.Name);
            }

            Console.WriteLine();
            Console.WriteLine("* 降冪排序：");
            var sortNameDesc = sortName.Sort(projectDocs.Children, false);

            foreach (var item in sortNameDesc)
            {
                Console.WriteLine(item.Name);
            }

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine();
            Console.WriteLine("** 按大小進行升冪或降冪排序 **");
            Console.WriteLine();

            ISortStrategy sorteSize = new SortBySizeStrategy();

            Console.WriteLine("* 升冪排序：");
            var sortSizeAsc = sorteSize.Sort(projectDocs.Children, true);

            foreach (var item in sortSizeAsc)
            {
                Console.WriteLine(item.Name);
            }

            Console.WriteLine();
            Console.WriteLine("* 降冪排序：");
            var sortSizeDesc = sorteSize.Sort(projectDocs.Children, false);

            foreach (var item in sortSizeDesc)
            {
                Console.WriteLine(item.Name);
            }

            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine();
            Console.WriteLine("** 按副檔名進行升冪或降冪排序 **");
            Console.WriteLine();

            ISortStrategy sortExtension = new SortByExtensionStrategy();

            Console.WriteLine("* 升冪排序：");
            var sortExtensionAsc = sortExtension.Sort(projectDocs.Children, true);

            foreach (var item in sortExtensionAsc)
            {
                Console.WriteLine(item.Name);
            }

            Console.WriteLine();
            Console.WriteLine("* 降冪排序：");
            var sortExtensionDesc = sortExtension.Sort(projectDocs.Children, false);

            foreach (var item in sortExtensionDesc)
            {
                Console.WriteLine(item.Name);
            }

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("----- 2.編輯功能 -----");
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("** 實作節點的複製 **");
            Console.WriteLine();
            Console.WriteLine("* 複製 專案文件 (Project_Docs)：");
            Console.WriteLine();

            root.DisplayRoot();

            var copy = projectDocs.Clone();
            root.Add(copy);

            Console.WriteLine();
            Console.WriteLine("* 貼上 專案文件 (Project_Docs)：");
            Console.WriteLine();

            root.DisplayRoot();

            Console.WriteLine();
            Console.WriteLine("* 刪除 專案文件 (Project_Docs)：");
            Console.WriteLine();

            root.Remove(copy);

            root.DisplayRoot();

            Console.WriteLine();
            Console.WriteLine("----- 3.標籤功能（Urgent 紅色、Work 藍色、Personal 綠色） -----");
            Console.WriteLine();

            apiDoc.AddTag(TagType.Personal);

            archive2025.AddTag(TagType.Personal);

            meetingDoc.AddTag(TagType.Work);

            root.DisplayRoot();

            apiDoc.ClearTags();
            archive2025.ClearTags();
            meetingDoc.ClearTags();

            Console.WriteLine();
            Console.WriteLine("----- 4.狀態管理 (Undo / Redo) -----");
            Console.WriteLine();

            CommandManager manager = new();

            Console.WriteLine();
            Console.WriteLine("* 以刪除為例：");

            projectDocs.DisplayRoot();

            manager.Execute(new DeleteCommand(projectDocs, apiDoc));

            Console.WriteLine();
            Console.WriteLine("* 刪除 API介面定義.docx：");

            projectDocs.DisplayRoot();

            manager.Undo();

            Console.WriteLine();
            Console.WriteLine("* 執行 Undo，復原刪除：");

            projectDocs.DisplayRoot();

            manager.Redo();

            Console.WriteLine();
            Console.WriteLine("* 執行 Redo，重新刪除：");

            projectDocs.DisplayRoot();

            Console.ReadKey();
        }
    }
}