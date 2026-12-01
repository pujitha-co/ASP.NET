namespace STEP1_ASP.NET.Middleware
{
    public class LoggingMiddleware
    {

        private readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Request Started");

            Console.WriteLine(
                "URL: " + context.Request.Path);

            await _next(context);

            Console.WriteLine("Response Completed");

            Console.WriteLine(
                "Status Code: " + context.Response.StatusCode);
        }
    }
}
