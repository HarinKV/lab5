using System.Collections.Generic;
using FileManager.Models;

namespace FileManager.Adapters
{
    public interface IFileSystem
    {
        List<FileItem> ListFiles(string path);
        byte[]? ReadFile(string path);
        bool WriteFile(string path, byte[] content);
        bool DeleteFile(string path);
        bool CreateFolder(string path);
        bool FileExists(string path);
        bool FolderExists(string path);
    }
}