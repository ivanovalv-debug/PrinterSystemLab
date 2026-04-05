using System;
using PrinterSystemLab.Components;
using PrinterSystemLab.Models;

namespace PrinterSystemLab
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Printer printer = new Printer();
            PrintQueue queue = new PrintQueue();
            Logger logger = new Logger();
            Dispatcher dispatcher = new Dispatcher();

            
            PrintSystemMediator mediator = new PrintSystemMediator(printer, queue, logger);
            dispatcher.SetMediator(mediator);

            
            Console.WriteLine("Сценарий 1: УСПЕШНО");
            Document doc1 = new Document("Report.pdf");
            doc1.SetMediator(mediator);
            doc1.AddToQueue(); 
            dispatcher.CommandProcessQueue(); 

            
            Console.WriteLine("\nСценарий 2: ОШИБКА");
            Document doc2 = new Document("Photo.jpg");
            doc2.SetMediator(mediator);

            printer.SimulateFailure = true; 
            doc2.AddToQueue();
            dispatcher.CommandProcessQueue(); 

            
            Console.WriteLine("\nСценарий 3: Сброс настроек и повторная попытка");
            doc2.Reset(); 
            doc2.AddToQueue();
            dispatcher.CommandProcessQueue(); 

            Console.WriteLine("\nВыполнено. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}