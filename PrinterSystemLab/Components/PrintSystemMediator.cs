using PrinterSystemLab.Core;
using PrinterSystemLab.Models;
using PrinterSystemLab.States;

namespace PrinterSystemLab.Components
{
    public class PrintSystemMediator : IMediator
    {
        private Printer _printer;
        private PrintQueue _queue;
        private Logger _logger;

        public PrintSystemMediator(Printer p, PrintQueue q, Logger l)
        {
            _printer = p; _queue = q; _logger = l;
            _printer.SetMediator(this);
            _queue.SetMediator(this);
            _logger.SetMediator(this);
        }

        public void Notify(Colleague sender, string ev, Document doc = null)
        {
            switch (ev)
            {
                case "AddToQueue":
                    _queue.EnqueueItem(doc);
                    break;
                case "Enqueued":
                    _logger.WriteMessage("Документ " + doc.Title + " в очереди.");
                    break;
                case "RequestPrint":
                    doc.SetState(new PrintingState());
                    _printer.StartPrint(doc);
                    break;
                case "PrintSuccess":
                    doc.CompletePrinting();
                    _logger.WriteMessage("Печать " + doc.Title + " завершена.");
                    break;
                case "PrintFailed":
                    doc.FailPrinting();
                    _logger.WriteMessage("ОШИБКА печати " + doc.Title);
                    break;
                case "ProcessQueue":
                    if (!_queue.IsEmpty)
                    {
                        Document next = _queue.DequeueItem();
                        next.SetMediator(this);
                        next.Print();
                    }
                    break;
            }
        }
    }
}