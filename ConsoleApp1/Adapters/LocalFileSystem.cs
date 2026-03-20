using System;
using System.Collections.Generic;
using System.IO;
using FileManager.Models;

namespace FileManager.Adapters
{
    public class LocalFileSystem : IFileSystem
    {
        public List<FileItem> ListFiles(string path)
        {
            var result = new List<FileItem>();

            if (!Directory.Exists(path))
                return result;

            try
            {
                // Получаем файлы
                foreach (var file in Directory.GetFiles(path))
                {
                    var fileInfo = new System.IO.FileInfo(file);
                    result.Add(new FileItem
                    {
                        Name = fileInfo.Name,
                        FullPath = fileInfo.FullName,
                        Size = fileInfo.Length,
                        IsDirectory = false,
                        ModifiedDate = fileInfo.LastWriteTime
                    });
                }

                // Получаем папки
                foreach (var dir in Directory.GetDirectories(path))
                {
                    var dirInfo = new DirectoryInfo(dir);
                    result.Add(new FileItem
                    {
                        Name = dirInfo.Name,
                        FullPath = dirInfo.FullName,
                        Size = 0,
                        IsDirectory = true,
                        ModifiedDate = dirInfo.LastWriteTime
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении директории: {ex.Message}");
            }

            return result;
        }

        public byte[]? ReadFile(string path)
        {
            try
            {
                return System.IO.File.ReadAllBytes(path);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
                return null;
            }
        }

        public bool WriteFile(string path, byte[] content)
        {
            try
            {
                System.IO.File.WriteAllBytes(path, content);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при записи файла: {ex.Message}");
                return false;
            }
        }

        public bool DeleteFile(string path)
        {
            try
            {
                System.IO.File.Delete(path);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении файла: {ex.Message}");
                return false;
            }
        }

        public bool CreateFolder(string path)
        {
            try
            {
                Directory.CreateDirectory(path);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании папки: {ex.Message}");
                return false;
            }
        }

        public bool FileExists(string path) => System.IO.File.Exists(path);
        public bool FolderExists(string path) => Directory.Exists(path);
    }
}