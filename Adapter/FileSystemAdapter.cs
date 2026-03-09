using System;
using System.Collections.Generic;
using System.Linq;
using FileManager.Composite;

namespace FileManager.Adapter
{
    /// <summary>
    /// Адаптер (Adapter) - преобразует интерфейс Composite к интерфейсу IFileSystem
    /// </summary>
    public class FileSystemAdapter : IFileSystem
    {
        private Folder _rootFolder;

        public FileSystemAdapter(Folder rootFolder)
        {
            _rootFolder = rootFolder;
        }

        public List<string> ListItems(string path)
        {
            var item = FindItemByPath(path);

            if (item is Folder folder)
            {
                return folder.GetChildren().Select(c => c.Name).ToList();
            }

            throw new InvalidOperationException($"Элемент '{path}' не является папкой или не существует");
        }

        public byte[] ReadFile(string path)
        {
            var item = FindItemByPath(path);

            if (item is FileManager.Composite.File file)
            {
                // Имитация чтения файла - возвращаем массив байт, заполненный случайными данными
                // В реальном приложении здесь было бы чтение с диска/облака
                byte[] data = new byte[file.GetSize()];
                new Random().NextBytes(data);
                Console.WriteLine($"  [Адаптер] Прочитан файл: {path} ({data.Length} байт)");
                return data;
            }

            throw new InvalidOperationException($"Элемент '{path}' не является файлом или не существует");
        }

        public void WriteFile(string path, byte[] data)
        {
            // Разбиваем путь на имя файла и путь к папке
            string[] pathParts = path.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
            string fileName = pathParts.Last();
            string folderPath = pathParts.Length > 1 ? string.Join("/", pathParts.Take(pathParts.Length - 1)) : "";

            // Находим целевую папку
            Folder targetFolder;
            if (string.IsNullOrEmpty(folderPath))
            {
                targetFolder = _rootFolder;
            }
            else
            {
                var folder = FindItemByPath(folderPath);
                if (folder is Folder f)
                    targetFolder = f;
                else
                    throw new InvalidOperationException($"Целевая папка '{folderPath}' не существует");
            }

            // Проверяем, существует ли уже такой файл
            var existingItem = targetFolder.GetChildren().FirstOrDefault(c => c.Name == fileName);
            if (existingItem != null)
            {
                targetFolder.Remove(existingItem);
            }

            // Создаем новый файл
            var newFile = new FileManager.Composite.File(fileName, data.Length);
            targetFolder.Add(newFile);

            Console.WriteLine($"  [Адаптер] Записан файл: {path} ({data.Length} байт)");
        }

        public void DeleteItem(string path)
        {
            // Разбиваем путь на элемент и его родительскую папку
            string[] pathParts = path.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (pathParts.Length == 0)
                throw new InvalidOperationException("Нельзя удалить корневую папку");

            string itemName = pathParts.Last();
            string parentPath = string.Join("/", pathParts.Take(pathParts.Length - 1));

            // Находим родительскую папку
            Folder parentFolder;
            if (string.IsNullOrEmpty(parentPath))
            {
                parentFolder = _rootFolder;
            }
            else
            {
                var parent = FindItemByPath(parentPath);
                if (parent is Folder f)
                    parentFolder = f;
                else
                    throw new InvalidOperationException($"Родительская папка '{parentPath}' не существует");
            }

            // Находим и удаляем элемент
            var itemToDelete = parentFolder.GetChildren().FirstOrDefault(c => c.Name == itemName);
            if (itemToDelete != null)
            {
                parentFolder.Remove(itemToDelete);
                Console.WriteLine($"  [Адаптер] Удален элемент: {path}");
            }
            else
            {
                throw new InvalidOperationException($"Элемент '{path}' не найден");
            }
        }

        public bool Exists(string path)
        {
            try
            {
                return FindItemByPath(path) != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Вспомогательный метод для поиска элемента по пути
        /// </summary>
        private FileSystemItem FindItemByPath(string path)
        {
            if (string.IsNullOrEmpty(path) || path == "/" || path == "\\")
                return _rootFolder;

            string[] pathParts = path.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);

            FileSystemItem currentItem = _rootFolder;

            foreach (string part in pathParts)
            {
                if (currentItem is Folder folder)
                {
                    var nextItem = folder.GetChildren().FirstOrDefault(c =>
                        c.Name.Equals(part, StringComparison.OrdinalIgnoreCase));

                    if (nextItem == null)
                        throw new InvalidOperationException($"Элемент '{part}' не найден в пути '{path}'");

                    currentItem = nextItem;
                }
                else
                {
                    throw new InvalidOperationException($"Путь '{path}' ведет к файлу, но ожидалась папка");
                }
            }

            return currentItem;
        }
    }
}