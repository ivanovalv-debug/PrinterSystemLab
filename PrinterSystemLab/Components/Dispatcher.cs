using PrinterSystemLab.Core;

namespace PrinterSystemLab.Components
{
    public class Dispatcher : Colleague
    {
        public void CommandProcessQueue()
        {
            _mediator.Notify(this, "ProcessQueue");
        }
    }
}