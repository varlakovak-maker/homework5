using System;
using FileManager.Composite;
using FileManager.Adapter;
using FileManager.Facade;

namespace FileManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Лабораторная работа №5: Структурные паттерны");
            Console.WriteLine("Компоновщик, Адаптер и Фасад");
            Console.WriteLine("========================================\n");

            // ========== ЭТАП 1: Демонстрация паттерна КОМПОНОВЩИК ==========
            Console.WriteLine("ЭТАП 1: Паттерн КОМПОНОВЩИК (Composite)");
            Console.WriteLine("----------------------------------------");

            // Создаем структуру папок и файлов
            var rootFolder = new Folder("Root");

            var documentsFolder = new Folder("Documents");
            documentsFolder.Add(new FileManager.Composite.File("resume.pdf", 102400)); // 100 KB
            documentsFolder.Add(new FileManager.Composite.File("cover_letter.docx", 51200)); // 50 KB

            var picturesFolder = new Folder("Pictures");
            picturesFolder.Add(new FileManager.Composite.File("vacation.jpg", 2048000)); // 2 MB
            picturesFolder.Add(new FileManager.Composite.File("family.png", 1024000)); // 1 MB

            var workFolder = new Folder("Work");
            workFolder.Add(new FileManager.Composite.File("report.xlsx", 256000)); // 250 KB
            workFolder.Add(new FileManager.Composite.File("presentation.pptx", 5120000)); // 5 MB

            var projectsFolder = new Folder("Projects");
            projectsFolder.Add(new FileManager.Composite.File("source.cs", 10240)); // 10 KB
            projectsFolder.Add(new FileManager.Composite.File("config.json", 2048)); // 2 KB
            workFolder.Add(projectsFolder);

            // Собираем структуру
            rootFolder.Add(documentsFolder);
            rootFolder.Add(picturesFolder);
            rootFolder.Add(workFolder);
            rootFolder.Add(new FileManager.Composite.File("readme.txt", 1024)); // 1 KB

            // Выводим структуру дерева
            Console.WriteLine("Структура файловой системы:");
            rootFolder.PrintContents();

            // Демонстрируем рекурсивный подсчет размера
            Console.WriteLine($"\nОбщий размер корневой папки: {rootFolder.GetSize()} байт " +
                              $"({rootFolder.GetSize() / 1024.0:F2} KB)\n");

            // Демонстрируем поиск элемента
            var foundItem = rootFolder.FindItemByName("source.cs");
            Console.WriteLine($"Поиск файла 'source.cs': {foundItem}");

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();

            // ========== ЭТАП 2 и 3: Демонстрация АДАПТЕРА и ФАСАДА ==========
            Console.WriteLine("\nЭТАП 2 и 3: Паттерны АДАПТЕР (Adapter) и ФАСАД (Facade)");
            Console.WriteLine("--------------------------------------------------------");

            // Создаем адаптер для нашей файловой системы
            var localFS = new FileSystemAdapter(rootFolder);

            // Демонстрируем работу адаптера
            Console.WriteLine("\nРабота через АДАПТЕР:");
            Console.WriteLine($"Содержимое папки 'Documents':");
            var documents = localFS.ListItems("Documents");
            foreach (var item in documents)
            {
                Console.WriteLine($"  - {item}");
            }

            // Читаем файл через адаптер
            Console.WriteLine("\nЧтение файла через адаптер:");
            var fileData = localFS.ReadFile("Documents/resume.pdf");
            Console.WriteLine($"  Прочитано {fileData.Length} байт");

            // Создаем второй адаптер (имитация облачного хранилища)
            var cloudRoot = new Folder("CloudRoot");
            var cloudFS = new FileSystemAdapter(cloudRoot);

            // ========== Демонстрация паттерна ФАСАД ==========
            Console.WriteLine("\n\nЭТАП 3: Работа через ФАСАД");
            Console.WriteLine("----------------------------------------");

            // Создаем фасад для синхронизации между локальной и облачной ФС
            var facade = new SyncFacade(localFS, cloudFS);

            // Демонстрация синхронизации папки
            Console.WriteLine("СИНХРОНИЗАЦИЯ ПАПКИ 'Work' в облако:");
            facade.SyncFolder("Work", "CloudRoot/WorkBackup");

            // Демонстрация резервного копирования
            Console.WriteLine("\nСОЗДАНИЕ РЕЗЕРВНОЙ КОПИИ:");
            facade.Backup("Documents", "CloudRoot");

            // Проверяем результат - смотрим содержимое облачной ФС
            Console.WriteLine("\nПроверка содержимого облачного хранилища:");
            cloudRoot.PrintContents();

            Console.WriteLine("\n========================================");
            Console.WriteLine("Работа программы завершена.");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}