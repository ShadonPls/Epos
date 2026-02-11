namespace Epos.Models
{
    public class ErrorLog
    {
        private ErrorLog() { }

        public int Id { get; private set; }
        public DateTime Timestamp { get; private set; }
        public string Level { get; private set; } = null!;
        public string Message { get; private set; } = null!;
        public string? StackTrace { get; private set; }

        public ErrorLog(string level, string message, string? stackTrace)
        {
            Level = level;
            Message = message;
            StackTrace = stackTrace;
            Timestamp = DateTime.UtcNow;
        }
    }

}
