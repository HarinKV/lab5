using System;

namespace FileManager.Composite
{
    public class FileLeaf : FileSystemComponent
    {
        private long _size;

        public FileLeaf(string name, long size) : base(name)
        {
            _size = size;
        }

        public override long GetSize() => _size;

        public override void Display(string indent = "")
        {
            Console.WriteLine($"{indent}📄 {Name} ({_size} байт)");
        }

        public override void Add(FileSystemComponent component)
        {
            throw new NotSupportedException("Файл не может содержать другие компоненты");
        }

        public override void Remove(FileSystemComponent component)
        {
            throw new NotSupportedException("Файл не может содержать другие компоненты");
        }

        public override FileSystemComponent? GetChild(int index)
        {
            throw new NotSupportedException("Файл не содержит дочерних компонентов");
        }
    }
}