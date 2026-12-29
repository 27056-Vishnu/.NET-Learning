namespace ProductManagement.Domain
{
    public class InvalidContinuationTokenException : Exception
    {
        public InvalidContinuationTokenException()
            : base("Continuation token is invalid or does not match the query.")
        {
        }
    }
}
