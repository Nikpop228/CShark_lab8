using System.IO;
using System.Text;
using System.IO.Compression;
using System.Threading.Tasks;
namespace FileFinder
{
    internal class Program
    {
        static string FindFile(string path, string filename)
        {
            string[] dirs = Directory.GetDirectories(path).Concat(new string[] { path }).ToArray();
            foreach (string dir in dirs)
            {
                string[] files = Directory.GetFiles(dir, $"*{filename}");
                foreach (string f in files)
                {
                    if (f == $"{dir}\\{filename}")
                    {
                        Console.WriteLine($"\nПуть к файлу: f");
                        using (StreamReader reader = new(f))
                        {
                            //// выделяем массив для считывания данных из файла
                            //byte[] buffer = new byte[fstream.Length];
                            //// считываем данные
                            //fstream.ReadExactly(buffer);
                            //// декодируем байты в строку
                            string textFromFile = reader.ReadToEnd();//Encoding.Default.GetString(buffer);
                            Console.WriteLine($"Текст из файла: {textFromFile}");
                        }
                        return f;
                    }
                }
            }
            return "NULL";
        }
        static async Task CompressAsync(string sourceFile, string compressedFile)
        {
            // поток для чтения исходного файла
            using FileStream sourceStream = new FileStream(sourceFile, FileMode.Open);
            // поток для записи сжатого файла
            using FileStream targetStream = File.Create(compressedFile);

            // поток архивации
            using GZipStream compressionStream = new GZipStream(targetStream, CompressionMode.Compress);
            await sourceStream.CopyToAsync(compressionStream); // копируем байты из одного потока в другой

            Console.WriteLine($"Сжатие файла {sourceFile} завершено.");
            Console.WriteLine($"Исходный размер: {sourceStream.Length}  сжатый размер: {targetStream.Length}");
        }
        static void CompressFile(string savePath, string realFilePath)
        {
            using (FileStream zipToOpen = new FileStream($"{savePath}", FileMode.Open))
            {
                using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Update))
                {
                    ZipArchiveEntry readmeEntry = archive.CreateEntry($"{realFilePath}");
                    using (StreamWriter writer = new StreamWriter(readmeEntry.Open()))
                    {
                        writer.WriteLine("Information about this package.");
                        writer.WriteLine("========================");
                    }
                }
            }
        }
        static async Task Main(string[] args)
        {
            Console.WriteLine("Укажите имя файла с расширением");
            string? filename = Console.ReadLine();
            Console.WriteLine("Укажите путь к предполагаемой директории");
            string? path = Console.ReadLine();

            string realFilePath = "NULL";
            if (path != null && filename != null && Directory.Exists(path))
            {
                realFilePath = FindFile(path, filename);
                if (realFilePath == "NULL")
                {
                    Console.WriteLine("Такого файла не существует");
                    return;
                }
            }
            else return;

            Console.WriteLine("Вы хотите сжать файл? (Y/n)");
            string? flagCompression = Console.ReadLine();
            if (flagCompression != null)
            {
                flagCompression.ToLower();
                if (flagCompression == "y")
                {
                    Console.WriteLine("Укажите полный путь к сжатому файлу в формате .gz");
                    string? savePath = Console.ReadLine();
                    if (savePath != null/* && !File.Exists(savePath)*/)
                    {
                        await CompressAsync(realFilePath, savePath);
                    }
                    //else Console.WriteLine("Такой директории не существует");
                    
                }
            }
        }
    }
}
