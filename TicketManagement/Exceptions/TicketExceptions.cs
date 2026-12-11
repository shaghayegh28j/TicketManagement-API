namespace TicketManagement.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    public class TicketNotFoundException : Exception
    {
        public TicketNotFoundException(Guid id)
            : base($"تیکت با این  {id} پیدا نشد.") { }
    }

    public class InvalidTransitionException : Exception
    {
        public InvalidTransitionException(string message) : base(message) { }
    }
}
