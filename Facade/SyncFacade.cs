using System;
using System.Collections.Generic;
using FileManager.Adapter;

namespace FileManager.Facade
{
    /// <summary>
    /// Фасад (Facade) - предоставляет простой интерфейс для сложных операций с файловыми системами
    /// </summary>
    public class SyncFacade
    {
        private IFileSystem _sourceFS;
        private IFileSystem _targetFS;

        public SyncFacade(IFileSystem source, IFileSystem target)
        {
            _sourceFS = source;
            _targetFS = target;
        }

        /// <summary>
        /// Синхронизировать содержимое исходной папки с целевой папкой
        /// </summary>
        public void SyncFolder(string sourcePath, string targetPath)
        {
            Console.WriteLine($"\n=== Начало синхронизации: {sourcePath} -> {targetPath} ===");

            try
            {
                // Проверяем существование исходной папки
                if (!_sourceFS.Exists(sourcePath))
                {
                    Console.WriteLine($"Ошибка: Исходная папка '{sourcePath}' не существует");
                    return;
                }

                // Получаем список элементов в исходной папке
                var items = _sourceFS.ListItems(sourcePath);
                Console.WriteLine($"Найдено элементов для синхронизации: {items.Count}");

                int syncedCount = 0;

                foreach (var itemName in items)
                {
                    string sourceItemPath = CombinePath(sourcePath, itemName);
                    string targetItemPath = CombinePath(targetPath, itemName);

                    try
                    {
                        // Пытаемся прочитать как файл (если это папка, ReadFile кинет исключение)
                        byte[] data = _sourceFS.ReadFile(sourceItemPath);

                        // Это файл - копируем его
                        _targetFS.WriteFile(targetItemPath, data);
                        syncedCount++;
                        Console.WriteLine($"  + Синхронизирован файл: {itemName}");
                    }
                    catch (InvalidOperationException)
                    {
                        // Это папка - рекурсивно синхронизируем её содержимое
                        Console.WriteLine($"  Обнаружена папка: {itemName}, рекурсивная синхронизация...");

                        // Создаем папку в целевой системе (если её нет)
                        try
                        {
                            // Для создания папки запишем пустой массив с специальным именем
                            // В реальном приложении нужен отдельный метод CreateDirectory
                            _targetFS.WriteFile(CombinePath(targetPath, itemName + ".folder"), new byte[0]);
                        }
                        catch { /* Папка уже существует */ }

                        // Рекурсивно синхронизируем содержимое папки
                        SyncFolder(sourceItemPath, targetItemPath);
                    }
                }

                Console.WriteLine($"=== Синхронизация завершена. Обработано файлов: {syncedCount} ===\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при синхронизации: {ex.Message}");
            }
        }

        /// <summary>
        /// Создать резервную копию папки
        /// </summary>
        public void Backup(string sourcePath, string backupPath)
        {
            Console.WriteLine($"\n*** Начало резервного копирования: {sourcePath} -> {backupPath} ***");

            try
            {
                // Добавляем временную метку к имени папки бэкапа
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFolderPath = CombinePath(backupPath, $"backup_{timestamp}");

                Console.WriteLine($"Папка для резервной копии: {backupFolderPath}");

                // Создаем корневую папку бэкапа
                _targetFS.WriteFile(backupFolderPath + ".folder", new byte[0]);

                // Выполняем синхронизацию (копирование) в папку бэкапа
                SyncFolder(sourcePath, backupFolderPath);

                Console.WriteLine($"*** Резервное копирование успешно завершено ***\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при резервном копировании: {ex.Message}");
            }
        }

        /// <summary>
        /// Простое копирование одного файла
        /// </summary>
        public void CopyFile(string sourcePath, string targetPath)
        {
            Console.WriteLine($"Копирование файла: {sourcePath} -> {targetPath}");

            try
            {
                byte[] data = _sourceFS.ReadFile(sourcePath);
                _targetFS.WriteFile(targetPath, data);
                Console.WriteLine("Копирование завершено успешно");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при копировании: {ex.Message}");
            }
        }

        /// <summary>
        /// Вспомогательный метод для объединения путей
        /// </summary>
        private string CombinePath(string path1, string path2)
        {
            if (string.IsNullOrEmpty(path1))
                return path2;

            path1 = path1.TrimEnd('/', '\\');
            return $"{path1}/{path2}";
        }
    }
}