namespace PrinterSystemLab.Core
{
    public abstract class Colleague
    {
        protected IMediator _mediator;

        public void SetMediator(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}
