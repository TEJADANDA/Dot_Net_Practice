namespace learningapi.Services
{
    public class ExceptionalMiddleware
    {
        private readonly ILogger<ExceptionalMiddleware> logger;
        private readonly RequestDelegate next;

        public ExceptionalMiddleware(ILogger<ExceptionalMiddleware> logger,RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;

        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "an exception occured");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new
                {
                    Message = "something went wrong on pur side",
                    ID=context.TraceIdentifier
                });
            }
        }

    }
}
