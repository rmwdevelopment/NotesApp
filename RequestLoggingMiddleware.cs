using System.Diagnostics;

namespace NotesApp
{
    public class RequestLoggingMiddleware
    {
        //Class variables
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        private static readonly object _filelock = new();
        private const string LogDirectory = "Logs";
        private const string LogFileName = "app.log";

        //Constructor
        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        //Async task to handle requests
        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                await _next(context);
            }
            finally
            {
                //Stop the stopwatch
                sw.Stop();

                //Get some session information
                var utc = DateTime.UtcNow.ToString("o");
                var method = context.Request.Method;
                var path = context.Request.Path.ToString();
                var status = context.Response.StatusCode;
                var ms = sw.ElapsedMilliseconds;

                var line = $"{utc} {method} {path} {status} {ms}ms";

                //Log to console
                _logger.LogInformation(line);

                //Try to log to a file
                try
                {
                    //Get the directory and file path
                    Directory.CreateDirectory(LogDirectory);
                    var fullPath = Path.Combine(LogDirectory, LogFileName);

                    //Lock the file and write
                    lock (_filelock)
                    {
                        File.AppendAllText(fullPath, line + Environment.NewLine);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to write to the log file.");
                }
            }
        }
    }
}
