using System;
using System.Collections.Generic;

namespace FileManager.Composite
{
    public class Folder : FileSystemComponent
    {
        private List<FileSystemComponent> _children = new List<FileSystemComponent>();

        public Folder(string name) : base(name) { }

        public override void Add(FileSystemComponent component)
        {
            _children.Add(component);
        }

        public override void Remove(FileSystemComponent component)
        {
            _children.Remove(component);
        }

        public override FileSystemComponent GetChild(int index)
        {
            return _children[index];
        }

        public override long GetSize()
        {
            long totalSize = 0;
            foreach (var child in _children)
            {
                totalSize += child.GetSize();
            }
            return totalSize;
        }

        public override void Display(string indent = "")
        {
            Console.WriteLine($"{indent}📁 {Name}/");
            foreach (var child in _children)
            {
                child.Display(indent + "  ");
            }
        }
    }
}