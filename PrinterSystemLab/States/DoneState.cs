using PrinterSystemLab.Core;
using PrinterSystemLab.Models;
using System;

namespace PrinterSystemLab.States
{
    public class DoneState : IDocumentState
    {
        public void AddToQueue(Document document) => Console.WriteLine("[FSM] Уже напечатано.");
        public void Print(Document document) => Console.WriteLine("[FSM] Уже напечатано.");
        public void CompletePrinting(Document document) { }
        public void FailPrinting(Document document) { }
        public void Reset(Document document) { }
    }
}