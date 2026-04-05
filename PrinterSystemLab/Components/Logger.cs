using System;
using PrinterSystemLab.Core;

namespace PrinterSystemLab.Components
{
    public class Logger : Colleague
    {
        public void WriteMessage(string message)
        {
            Console.WriteLine("ЛОГ: " + message);
        }
    }
}