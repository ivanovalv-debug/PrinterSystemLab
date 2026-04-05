using PrinterSystemLab.Core;
using PrinterSystemLab.Models;
using System;

namespace PrinterSystemLab.States
{
    public class NewState : IDocumentState
    {
        public void AddToQueue(Document document)
        {
            document.NotifyMediator("AddToQueue");
        }

        public void Print(Document document)
        {
            document.NotifyMediator("RequestPrint");
        }

        public void CompletePrinting(Document document) { }
        public void FailPrinting(Document document) { }
        public void Reset(Document document) => Console.WriteLine("[FSM] Документ уже готов к работе.");
    }
}