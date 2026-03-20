using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileManager.Adapters;
using FileManager.Composite;
using FileManager.Models;

namespace FileManager.Facade
{
    public class FileManagerFacade
    {
        private IFileSystem _localFS;
        private IFileSystem _ftpFS;
        private IFileSystem _cloudFS;

        public FileManagerFacade()
        {
            _localFS = new LocalFileSystem();
            _ftpFS = new FtpFileSystem("ftp://localhost/", "user", "pass");
            _cloudFS = new CloudStorage("fake_token_123");
        }

        public Folder? BuildFileSystemTree(string rootPath, IFileSystem fileSystem)
        {
            if (string.IsNullOrEmpty(rootPath))
                return null;

            var root = new Folder(Path.GetFileName(rootPath) ?? "Root");

            try
            {
                var items = fileSystem.ListFiles(rootPath);

                foreach (var item in items)
                {
                    if (item.IsDirectory)
                    {
                        var subFolder = BuildFileSystemTree(item.FullPath, fileSystem);
                        if (subFolder != null)
                            root.Add(subFolder);
                    }
                    else
                    {
                        root.Add(new FileLeaf(item.Name, item.Size));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при построении дерева: {ex.Message}");
            }

            return root;
        }

        public bool SyncFolderToCloud(string localPath, string cloudPath)
        {
            if (string.IsNullOrEmpty(localPath) || string.IsNullOrEmpty(cloudPath))
            {
                Console.WriteLine("❌ Пути не могут быть пустыми");
                return false;
            }

            Console.WriteLine($"\n🔄 Синхронизация {localPath} с облаком {cloudPath}...");

            try
            {
                var localItems = _localFS.ListFiles(localPath);

                foreach (var item in localItems)
                {
                    string cloudItemPath = cloudPath + "/" + item.Name;

                    if (item.IsDirectory)
                    {
                        if (!_cloudFS.FolderExists(cloudItemPath))
                        {
                            _cloudFS.CreateFolder(cloudItemPath);
                        }
                        SyncFolderToCloud(item.FullPath, cloudItemPath);
                    }
                    else
                    {
                        var content = _localFS.ReadFile(item.FullPath);
                        if (content != null)
                        {
                            _cloudFS.WriteFile(cloudItemPath, content);
                            Console.WriteLine($"  ✓ {item.Name} синхронизирован");
                        }
                    }
                }

                Console.WriteLine("✅ Синхронизация завершена");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка синхронизации: {ex.Message}");
                return false;
            }
        }

        public bool CreateBackup(string sourcePath, string backupPath)
        {
            if (string.IsNullOrEmpty(sourcePath) || string.IsNullOrEmpty(backupPath))
            {
                Console.WriteLine("❌ Пути не могут быть пустыми");
                return false;
            }

            Console.WriteLine($"\n💾 Создание резервной копии {sourcePath} на FTP {backupPath}...");

            try
            {
                var items = _localFS.ListFiles(sourcePath);

                foreach (var item in items)
                {
                    string ftpItemPath = backupPath + "/" + item.Name;

                    if (item.IsDirectory)
                    {
                        if (!_ftpFS.FolderExists(ftpItemPath))
                        {
                            _ftpFS.CreateFolder(ftpItemPath);
                        }
                        CreateBackup(item.FullPath, ftpItemPath);
                    }
                    else
                    {
                        var content = _localFS.ReadFile(item.FullPath);
                        if (content != null)
                        {
                            _ftpFS.WriteFile(ftpItemPath, content);
                            Console.WriteLine($"  ✓ {item.Name} скопирован");
                        }
                    }
                }

                Console.WriteLine("✅ Резервное копирование завершено");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка резервного копирования: {ex.Message}");
                return false;
            }
        }

        public long CalculateFolderSize(string path, IFileSystem fileSystem)
        {
            if (string.IsNullOrEmpty(path))
                return 0;

            long totalSize = 0;
            var items = fileSystem.ListFiles(path);

            foreach (var item in items)
            {
                if (item.IsDirectory)
                {
                    totalSize += CalculateFolderSize(item.FullPath, fileSystem);
                }
                else
                {
                    totalSize += item.Size;
                }
            }

            return totalSize;
        }

        public List<string> FindFiles(string rootPath, string searchPattern, IFileSystem fileSystem)
        {
            var results = new List<string>();
            if (!string.IsNullOrEmpty(rootPath))
            {
                SearchFiles(rootPath, searchPattern, fileSystem, results);
            }
            return results;
        }

        private void SearchFiles(string path, string pattern, IFileSystem fileSystem, List<string> results)
        {
            var items = fileSystem.ListFiles(path);

            foreach (var item in items)
            {
                if (!item.IsDirectory && item.Name.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(item.FullPath);
                }
                else if (item.IsDirectory)
                {
                    SearchFiles(item.FullPath, pattern, fileSystem, results);
                }
            }
        }

        public void DisplayFileSystem(string path, IFileSystem fileSystem)
        {
            if (string.IsNullOrEmpty(path))
            {
                Console.WriteLine("❌ Путь не может быть пустым");
                return;
            }

            var root = BuildFileSystemTree(path, fileSystem);
            if (root != null)
            {
                Console.WriteLine($"\n📊 Структура {path}:");
                root.Display();
                Console.WriteLine($"\nОбщий размер: {FormatSize(root.GetSize())}");
            }
        }

        private string FormatSize(long bytes)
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