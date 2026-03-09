using System.Collections.Generic;

namespace FileManager.Adapter
{
    /// <summary>
    /// Целевой интерфейс (Target), с которым работает клиент
    /// Предоставляет единый способ работы с разными файловыми системами
    /// </summary>
    public interface IFileSystem
    {
        /// <summary>
        /// Получить список имен элементов в указанной папке
        /// </summary>
        List<string> ListItems(string path);

        /// <summary>
        /// Прочитать содержимое файла
        /// </summary>
        byte[] ReadFile(string path);

        /// <summary>
        /// Записать данные в файл
        /// </summary>
        void WriteFile(string path, byte[] data);

        /// <summary>
        /// Удалить элемент (файл или папку)
        /// </summary>
        void DeleteItem(string path);

        /// <summary>
        /// Проверить, существует ли элемент
        /// </summary>
        bool Exists(string path);
    }
}