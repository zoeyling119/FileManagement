using System;

namespace Project_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Directory root = new("我的根目錄 (Root)");

            Directory projectDocs = new("專案文件 (Project_Docs)");

            projectDocs.Add(new WordFile("需求規格書.docx", 500, 35));

            projectDocs.Add(new WordFile("API介面定義.docx", 120, 12));

            projectDocs.Add(new ImageFile("系統架構圖.png", 2048, 1920, 1080));

            Directory personalNotes = new("個人筆記 (Personal_Notes)");

            personalNotes.Add(new TextFile("待辦清單.txt", 1, "UTF-8"));

            Directory archive2025 = new("2025備份 (Archive_2025)");

            archive2025.Add(new WordFile("會議記錄.docx", 200, 5));

            personalNotes.Add(archive2025);

            root.Add(projectDocs);
            root.Add(personalNotes);

            root.Add(new TextFile("README.txt", 0.5, "ASCII"));

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("檔案階層 (Composite)");
            Console.WriteLine();

            root.DisplayRoot();

            Console.ReadKey();
        }
    }
}