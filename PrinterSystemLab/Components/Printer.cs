using System;
using PrinterSystemLab.Core;
using PrinterSystemLab.Models;

namespace PrinterSystemLab.Components
{
    public class Printer : Colleague
    {
        public bool SimulateFailure { get; set; } = false;

        public void StartPrint(Document document)
        {
            Console.WriteLine("Принтер: Начата печать документа " + document.Title);
            if (SimulateFailure)
            {
                SimulateFailure = false;
                _mediator.Notify(this, "PrintFailed", document);
            }
            else
            {
                _mediator.Notify(this, "PrintSuccess", document);
            }
        }
    }
}