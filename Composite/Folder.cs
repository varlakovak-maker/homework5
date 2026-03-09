using System;
using System.Collections.Generic;
using System.Linq;

namespace FileManager.Composite
{
    /// <summary>
    /// Составной узел (Composite) - папка
    /// </summary>
    public class Folder : FileSystemItem
    {
        private List<FileSystemItem> _children = new List<FileSystemItem>();

        public Folder(string name) : base(name)
        {
        }

        public override void Add(FileSystemItem item)
        {
            _children.Add(item);
        }

        public override void Remove(FileSystemItem item)
        {
            _children.Remove(item);
        }

        public override FileSystemItem GetChild(int index)
        {
            if (index >= 0 && index < _children.Count)
                return _children[index];
            return null;
        }

        public override IReadOnlyList<FileSystemItem> GetChildren()
        {
            return _children.AsReadOnly();
        }

        public override long GetSize()
        {
            // Рекурсивный подсчет размера всех элементов в папке
            return _children.Sum(child => child.GetSize());
        }

        /// <summary>
        /// Поиск элемента по имени (для демонстрации рекурсивного обхода)
        /// </summary>
        public FileSystemItem FindItemByName(string name)
        {
            if (Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                return this;

            foreach (var child in _children)
            {
                if (child is Folder folder)
                {
                    var found = folder.FindItemByName(name);
                    if (found != null)
                        return found;
                }
                else if (child.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return child;
                }
            }

            return null;
        }

        public override string ToString()
        {
            return $"Папка: {Name} (содержит {_children.Count} элементов, общий размер: {GetSize()} байт)";
        }

        /// <summary>
        /// Вывод содержимого папки в виде дерева (для демонстрации)
        /// </summary>
        public void PrintContents(string indent = "")
        {
            Console.WriteLine($"{indent}+ {Name}/");

            foreach (var child in _children)
            {
                if (child is Folder folder)
                {
                    folder.PrintContents(indent + "  ");
                }
                else
                {
                    Console.WriteLine($"{indent}  - {child.Name} ({child.GetSize()} байт)");
                }
            }
        }
    }
}