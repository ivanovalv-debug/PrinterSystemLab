using PrinterSystemLab.Core;
using PrinterSystemLab.Models;
using System;

namespace PrinterSystemLab.States
{
    public class PrintingState : IDocumentState
    {
        public void AddToQueue(Document document) => Console.WriteLine("[FSM] Ошибка: Документ уже печатается!");
        public void Print(Document document) => Console.WriteLine("[FSM] Печать уже идет.");
        public void CompletePrinting(Document document) => document.SetState(new DoneState());
        public void FailPrinting(Document document) => document.SetState(new ErrorState());
        public void Reset(Document document) { }
    }
}
