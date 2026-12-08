namespace ExceptionHandler.Exceptions
{
    public class RecordNotFoundException : Exception
    {
        public RecordNotFoundException()
        {
        }

        public RecordNotFoundException(string? message)
        : base($"Item not found {message}")
        {
        }
    }
}
