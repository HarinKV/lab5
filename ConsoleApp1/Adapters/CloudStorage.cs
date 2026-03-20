using System;
using System.Collections.Generic;
using System.Text;
using FileManager.Models;

namespace FileManager.Adapters
{
    public class CloudStorage : IFileSystem
    {
        private Dictionary<string, CloudFileItem> _storage = new Dictionary<string, CloudFileItem>();
        private string _accessToken;

        public CloudStorage(string accessToken)
        {
            _accessToken = accessToken ?? throw new ArgumentNullException(nameof(accessToken));
            InitializeMockData();
        }

        private void InitializeMockData()
        {
            _storage["/"] = new CloudFileItem { Name = "root", IsDirectory = true, Content = Array.Empty<byte>() };
            _storage["/Documents"] = new CloudFileItem { Name = "Documents", IsDirectory = true, Content = Array.Empty<byte>() };
            _storage["/Documents/notes.txt"] = new CloudFileItem
            {
                Name = "notes.txt",
                IsDirectory = false,
                Size = 1024,
                Content = Encoding.UTF8.GetBytes("Test notes content")
            };
            _storage["/Photos"] = new CloudFileItem { Name = "Photos", IsDirectory = true, Content = Array.Empty<byte>() };
            _storage["/Photos/vacation.jpg"] = new CloudFileItem
            {
                Name = "vacation.jpg",
                IsDirectory = false,
                Size = 2048576,
                Content = new byte[2048576]
            };
        }

        public List<FileItem> ListFiles(string path)
        {
            var result = new List<FileItem>();
            path = NormalizePath(path);

            foreach (var item in _storage)
            {
                if (item.Key.StartsWith(path) && item.Key != path)
                {
                    string relativePath = item.Key.Substring(path.Length).Trim('/');
                    if (!relativePath.Contains("/"))
                    {
                        result.Add(new FileItem
                        {
                            Name = item.Value.Name,
                            FullPath = item.Key,
                            Size = item.Value.Size,
                            IsDirectory = item.Value.IsDirectory,
                            ModifiedDate = DateTime.Now
                        });
                    }
                }
            }

            return result;
        }

        public byte[]? ReadFile(string path)
        {
            path = NormalizePath(path);
            if (_storage.ContainsKey(path) && !_storage[path].IsDirectory)
            {
                return _storage[path].Content;
            }
            return null;
        }

        public bool WriteFile(string path, byte[] content)
        {
            path = NormalizePath(path);
            var name = path.Substring(path.LastIndexOf('/') + 1);

            _storage[path] = new CloudFileItem
            {
                Name = name,
                IsDirectory = false,
                Size = content.Length,
                Content = content ?? Array.Empty<byte>()
            };

            Console.WriteLine($"[Облако] Файл {name} загружен ({content.Length} байт)");
            return true;
        }

        public bool DeleteFile(string path)
        {
            path = NormalizePath(path);
            return _storage.Remove(path);
        }

        public bool CreateFolder(string path)
        {
            path = NormalizePath(path);
            var name = path.Substring(path.LastIndexOf('/') + 1);

            _storage[path] = new CloudFileItem
            {
                Name = name,
                IsDirectory = true,
                Size = 0,
                Content = Array.Empty<byte>()
            };

            Console.WriteLine($"[Облако] Папка {name} создана");
            return true;
        }

        public bool FileExists(string path)
        {
            path = NormalizePath(path);
            return _storage.ContainsKey(path) && !_storage[path].IsDirectory;
        }

        public bool FolderExists(string path)
        {
            path = NormalizePath(path);
            return _storage.ContainsKey(path) && _storage[path].IsDirectory;
        }

        private string NormalizePath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return "/";

            path = path.Replace('\\', '/');
            if (!path.StartsWith("/"))
                path = "/" + path;

            if (path.EndsWith("/") && path.Length > 1)
                path = path.TrimEnd('/');

            return path;
        }

        private class CloudFileItem
        {
            public string Name { get; set; } = string.Empty;
            public bool IsDirectory { get; set; }
            public long Size { get; set; }
            public byte[] Content { get; set; } = Array.Empty<byte>();
        }
    }
}