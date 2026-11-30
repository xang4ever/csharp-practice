using System.Text;
using Practice.Oop;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var product = ProductConsoleReader.Read();

Console.WriteLine();
Console.WriteLine("Информация о товаре:");
Console.WriteLine(product);

var status = product.IsExpired(DateTime.Today) ? "просрочен" : "годен";
Console.WriteLine($"На сегодня товар {status}.");