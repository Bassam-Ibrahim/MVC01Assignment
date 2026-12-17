namespace MVC01Assignment.CustomMiddilewares
{
   
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            await _next.Invoke(context);
            watch.Stop();
            Console.WriteLine($"Request processed in {watch.ElapsedMilliseconds} ms");   
        }

    }
}
