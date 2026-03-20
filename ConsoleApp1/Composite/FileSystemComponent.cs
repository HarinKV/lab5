using System.Collections.Generic;

namespace FileManager.Composite
{
    public abstract class FileSystemComponent
    {
        public string Name { get; protected set; }

        protected FileSystemComponent(string name)
        {
            Name = name;
        }

        public abstract long GetSize();
        public abstract void Display(string indent = "");
        public abstract void Add(FileSystemComponent component);
        public abstract void Remove(FileSystemComponent component);
        public abstract FileSystemComponent GetChild(int index);
    }
}