using System;
using FileManager.Adapters;
using FileManager.Composite;
using FileManager.Facade;
using FileManager.Models;

namespace FileManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("📁 Файловый менеджер с паттернами Composite, Adapter и Facade\n");

            var facade = new FileManagerFacade();

            while (true)
            {
                ShowMenu();
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestComposite();
                        break;
                    case "2":
                        TestAdapter();
                        break;
                    case "3":
                        TestFacade(facade);
                        break;
                    case "4":
                        TestSync(facade);
                        break;
                    case "5":
                        TestBackup(facade);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Тест паттерна Composite (построение дерева)");
            Console.WriteLine("2. Тест паттерна Adapter (работа с разными ФС)");
            Console.WriteLine("3. Тест паттерна Facade (упрощенные операции)");
            Console.WriteLine("4. Синхронизация с облаком");
            Console.WriteLine("5. Создание резервной копии на FTP");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");
        }

        static void TestComposite()
        {
            Console.WriteLine("\n--- Тест паттерна Composite ---\n");

            var root = new Folder("Root");

            var documents = new Folder("Documents");
            documents.Add(new FileLeaf("resume.docx", 102400));
            documents.Add(new FileLeaf("cover_letter.pdf", 51200));

            var photos = new Folder("Photos");
            photos.Add(new FileLeaf("vacation.jpg", 2048576));
            photos.Add(new FileLeaf("family.png", 1048576));

            var work = new Folder("Work");
            work.Add(new FileLeaf("presentation.pptx", 5242880));

            photos.Add(work);
            root.Add(documents);
            root.Add(photos);
            root.Add(new FileLeaf("notes.txt", 1024));

            Console.WriteLine("Построенная структура:");
            root.Display();
            Console.WriteLine($"\nОбщий размер: {FormatSize(root.GetSize())}");
        }

        static void TestAdapter()
        {
            Console.WriteLine("\n--- Тест паттерна Adapter ---\n");

            var localFS = new LocalFileSystem();
            var ftpFS = new FtpFileSystem("ftp://localhost/", "user", "pass");
            var cloudFS = new CloudStorage("token123");

            string testPath = @"C:\Test";

            Console.WriteLine("Локальная ФС:");
            var localFiles = localFS.ListFiles(testPath);
            foreach (var file in localFiles)
            {
                Console.WriteLine($"  {file}");
            }

            Console.WriteLine("\nFTP сервер:");
            var ftpFiles = ftpFS.ListFiles("/");
            foreach (var file in ftpFiles)
            {
                Console.WriteLine($"  {file}");
            }

            Console.WriteLine("\nОблачное хранилище:");
            var cloudFiles = cloudFS.ListFiles("/");
            foreach (var file in cloudFiles)
            {
                Console.WriteLine($"  {file}");
            }
        }

        static void TestFacade(FileManagerFacade facade)
        {
            Console.WriteLine("\n--- Тест паттерна Facade ---\n");

            var localFS = new LocalFileSystem();
            string testPath = @"C:\Test";

            if (localFS.FolderExists(testPath))
            {
                facade.DisplayFileSystem(testPath, localFS);

                Console.WriteLine("\nПоиск файлов .txt:");
                var found = facade.FindFiles(testPath, ".txt", localFS);
                foreach (var file in found)
                {
                    Console.WriteLine($"  Найден: {file}");
                }

                long size = facade.CalculateFolderSize(testPath, localFS);
                Console.WriteLine($"\nОбщий размер папки: {FormatSize(size)}");
            }
            else
            {
                Console.WriteLine($"Папка {testPath} не существует. Используем тестовые данные.");

                var root = new Folder("Test");
                root.Add(new FileLeaf("test1.txt", 1024));
                root.Add(new FileLeaf("test2.txt", 2048));
                var sub = new Folder("Subfolder");
                sub.Add(new FileLeaf("test3.txt", 512));
                root.Add(sub);

                root.Display();
                Console.WriteLine($"\nОбщий размер: {FormatSize(root.GetSize())}");
            }
        }

        static void TestSync(FileManagerFacade facade)
        {
            Console.WriteLine("\n--- Синхронизация с облаком ---\n");

            Console.Write("Введите локальный путь для синхронизации (например, C:\\Test): ");
            string? localPath = Console.ReadLine();

            Console.Write("Введите путь в облаке (например, /MyFiles): ");
            string? cloudPath = Console.ReadLine();

            if (!string.IsNullOrEmpty(localPath) && !string.IsNullOrEmpty(cloudPath))
            {
                facade.SyncFolderToCloud(localPath, cloudPath);
            }
            else
            {
                Console.WriteLine("❌ Пути не могут быть пустыми");
            }
        }

        static void TestBackup(FileManagerFacade facade)
        {
            Console.WriteLine("\n--- Резервное копирование на FTP ---\n");

            Console.Write("Введите локальный путь для бэкапа (например, C:\\Important): ");
            string? sourcePath = Console.ReadLine();

            Console.Write("Введите путь на FTP (например, /Backup): ");
            string? backupPath = Console.ReadLine();

            if (!string.IsNullOrEmpty(sourcePath) && !string.IsNullOrEmpty(backupPath))
            {
                facade.CreateBackup(sourcePath, backupPath);
            }
            else
            {
                Console.WriteLine("❌ Пути не могут быть пустыми");
            }
        }

        static string FormatSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}