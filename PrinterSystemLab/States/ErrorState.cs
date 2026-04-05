using PrinterSystemLab.Core;
using PrinterSystemLab.Models;
using System;

namespace PrinterSystemLab.States
{
    public class ErrorState : IDocumentState
    {
        public void Print(Document document) => Console.WriteLine("[FSM] Ошибка! Сначала сбросьте документ.");
        public void AddToQueue(Document document) => Console.WriteLine("[FSM] Ошибка! Нельзя в очередь.");
        public void CompletePrinting(Document document) { }
        public void FailPrinting(Document document) { }

        public void Reset(Document document)
        {
            document.SetState(new NewState());
            Console.WriteLine("[FSM] Ошибка устранена. Документ готов.");
        }
    }
}