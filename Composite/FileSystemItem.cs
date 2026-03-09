using System;
using System.Collections.Generic;

namespace FileManager.Composite
{
    /// <summary>
    /// Базовый компонент (Component) для паттерна Composite
    /// Представляет элемент файловой системы (файл или папку)
    /// </summary>
    public abstract class FileSystemItem
    {
        public string Name { get; set; }

        protected FileSystemItem(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Получить размер элемента (для файла - свой размер, для папки - суммарный размер всех вложенных элементов)
        /// </summary>
        public abstract long GetSize();

        /// <summary>
        /// Добавить дочерний элемент (для папки)
        /// </summary>
        public virtual void Add(FileSystemItem item)
        {
            throw new InvalidOperationException("Операция не поддерживается для данного типа элемента");
        }

        /// <summary>
        /// Удалить дочерний элемент (для папки)
        /// </summary>
        public virtual void Remove(FileSystemItem item)
        {
            throw new InvalidOperationException("Операция не поддерживается для данного типа элемента");
        }

        /// <summary>
        /// Получить дочерний элемент по индексу (для папки)
        /// </summary>
        public virtual FileSystemItem GetChild(int index)
        {
            throw new InvalidOperationException("Операция не поддерживается для данного типа элемента");
        }

        /// <summary>
        /// Получить все дочерние элементы (для папки)
        /// </summary>
        public virtual IReadOnlyList<FileSystemItem> GetChildren()
        {
            throw new InvalidOperationException("Операция не поддерживается для данного типа элемента");
        }
    }
}