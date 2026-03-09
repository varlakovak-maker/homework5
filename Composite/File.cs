using System;

namespace FileManager.Composite
{
    /// <summary>
    /// Листовой узел (Leaf) - файл
    /// </summary>
    public class File : FileSystemItem
    {
        private long _size;

        public File(string name, long size) : base(name)
        {
            _size = size;
        }

        public override long GetSize()
        {
            return _size;
        }

        public override string ToString()
        {
            return $"Файл: {Name} ({_size} байт)";
        }
    }
}