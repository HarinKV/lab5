using System;

namespace FileManager.Models
{
    public class FileItem
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public long Size { get; set; }
        public bool IsDirectory { get; set; }
        public DateTime ModifiedDate { get; set; }

        public override string ToString()
        {
            return $"{Name} ({(IsDirectory ? "Папка" : "Файл")}) - {Size} байт";
        }
    }
}