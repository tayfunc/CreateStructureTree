using System;
using System.IO;
using System.Linq;

namespace CreateStructureTree
{
    using System;
    using System.IO;
    using System.Linq;

    // Kullanım örneği
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ağaç yapısını oluşturmak istediğiniz klasörün adresini belirtin:");

            string solutionPath = Console.ReadLine();

            if (!Directory.Exists(solutionPath))
            {
                Console.WriteLine("Path not found!");
                return;
            }

            Console.WriteLine();

            SolutionStructurePrinter.PrintSolutionStructure(solutionPath);

            SolutionStructurePrinter.PrintSolutionStats(solutionPath);

            Console.ReadKey();
        }
    }

    public static class SolutionStructurePrinter
    {
        public static void PrintSolutionStructure(string rootPath)
        {
            if (!Directory.Exists(rootPath))
            {
                Console.WriteLine("Path not found!");
                return;
            }

            Console.WriteLine("=== SOLUTION STRUCTURE ===");
            PrintDirectoryContents(rootPath, "", true);
        }

        private static void PrintDirectoryContents(string path, string indent, bool isLast)
        {
            var directory = new DirectoryInfo(path);

            // Klasör adını yazdır
            Console.WriteLine($"{indent}{(isLast ? "└──" : "├──")} {directory.Name}/");

            // Yeni indent değerini hesapla
            string newIndent = indent + (isLast ? "    " : "│   ");

            // Önce dosyaları listele
            var files = directory.GetFiles()
                .Where(f => !f.Name.EndsWith(".user") && !f.Name.EndsWith(".tmp"))
                .OrderBy(f => f.Name)
                .ToArray();

            for (int i = 0; i < files.Length; i++)
            {
                bool fileIsLast = (i == files.Length - 1) && (directory.GetDirectories().Length == 0);
                string filePrefix = fileIsLast ? "└──" : "├──";
                string fileIcon = GetFileIcon(files[i].Extension);

                Console.WriteLine($"{newIndent}{filePrefix} {files[i].Name} {fileIcon}");
            }

            // Sonra klasörleri listele (skip listesi ile)
            var directories = directory.GetDirectories()
                .Where(d => !ShouldSkipDirectory(d.Name))
                .OrderBy(d => d.Name)
                .ToArray();

            for (int i = 0; i < directories.Length; i++)
            {
                bool dirIsLast = (i == directories.Length - 1);
                PrintDirectoryContents(directories[i].FullName, newIndent, dirIsLast);
            }
        }

        private static bool ShouldSkipDirectory(string dirName)
        {
            string[] skipDirs = { "bin", "obj", ".vs", ".git", ".idea", "packages", "node_modules", "Debug", "Release", "__pycache__" };
            return skipDirs.Contains(dirName, StringComparer.OrdinalIgnoreCase);
        }

        private static string GetFileIcon(string extension)
        {
            string lowerExt = extension.ToLower();

            switch (lowerExt)
            {
                case ".cs":
                    return "[C#]";
                case ".xaml":
                    return "[XAML]";
                case ".xml":
                    return "[XML]";
                case ".json":
                    return "[JSON]";
                case ".config":
                    return "[CONFIG]";
                case ".txt":
                    return "[TXT]";
                case ".md":
                    return "[MD]";
                case ".sql":
                    return "[SQL]";
                case ".html":
                case ".htm":
                    return "[HTML]";
                case ".css":
                    return "[CSS]";
                case ".js":
                    return "[JS]";
                case ".ts":
                    return "[TS]";
                case ".py":
                    return "[PY]";
                case ".java":
                    return "[JAVA]";
                case ".cpp":
                case ".c":
                    return "[C/C++]";
                case ".dll":
                    return "[DLL]";
                case ".exe":
                    return "[EXE]";
                case ".png":
                case ".jpg":
                case ".jpeg":
                case ".gif":
                case ".bmp":
                    return "[IMG]";
                case ".zip":
                case ".rar":
                case ".7z":
                    return "[ARCHIVE]";
                case ".pdf":
                    return "[PDF]";
                case ".doc":
                case ".docx":
                    return "[DOC]";
                case ".xls":
                case ".xlsx":
                    return "[XLS]";
                case ".ppt":
                case ".pptx":
                    return "[PPT]";
                case ".sln":
                    return "[SOLUTION]";
                case ".csproj":
                    return "[PROJECT]";
                case "":
                    return "[FILE]";
                default:
                    if (!string.IsNullOrEmpty(extension))
                    {
                        return $"[{extension.ToUpper().TrimStart('.')}]";
                    }
                    return "[FILE]";
            }
        }

        // İstatistikleri gösteren metod
        public static void PrintSolutionStats(string rootPath)
        {
            if (!Directory.Exists(rootPath))
                return;

            var allFiles = Directory.GetFiles(rootPath, "*.*", SearchOption.AllDirectories)
                .Where(f => !ShouldSkipDirectory(Path.GetDirectoryName(f)))
                .ToList();

            var csFiles = allFiles.Where(f => f.EndsWith(".cs")).ToList();
            var xamlFiles = allFiles.Where(f => f.EndsWith(".xaml")).ToList();
            var projectFiles = allFiles.Where(f => f.EndsWith(".csproj")).ToList();
            var solutionFiles = allFiles.Where(f => f.EndsWith(".sln")).ToList();

            Console.WriteLine("\n=== SOLUTION STATISTICS ===");
            Console.WriteLine($"Solution Files: {solutionFiles.Count}");
            Console.WriteLine($"Project Files: {projectFiles.Count}");
            Console.WriteLine($"C# Files: {csFiles.Count}");
            Console.WriteLine($"XAML Files: {xamlFiles.Count}");
            Console.WriteLine($"Total Files: {allFiles.Count}");

            // Line count (approx)
            try
            {
                int totalLines = 0;
                foreach (string csFile in csFiles)
                {
                    string[] lines = File.ReadAllLines(csFile);
                    totalLines += lines.Length;
                }
                Console.WriteLine($"Total Lines of C# Code: {totalLines:N0}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Total Lines of Code: [Error: {ex.Message}]");
            }
        }
    }
}
