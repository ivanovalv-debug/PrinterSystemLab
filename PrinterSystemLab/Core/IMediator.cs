using PrinterSystemLab.Models;

namespace PrinterSystemLab.Core
{
    public interface IMediator
    {
        void Notify(Colleague sender, string ev, Document document = null);
    }
}