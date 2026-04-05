using System.Collections.Generic;
using PrinterSystemLab.Core;
using PrinterSystemLab.Models;

namespace PrinterSystemLab.Components
{
    public class PrintQueue : Colleague
    {
        private Queue<Document> _items = new Queue<Document>();
        public bool IsEmpty => _items.Count == 0;

        public void EnqueueItem(Document document)
        {
            _items.Enqueue(document);
            _mediator.Notify(this, "Enqueued", document);
        }

        public Document DequeueItem() => _items.Count > 0 ? _items.Dequeue() : null;
    }
}