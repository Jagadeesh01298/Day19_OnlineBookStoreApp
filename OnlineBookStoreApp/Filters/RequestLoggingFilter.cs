using Microsoft.AspNetCore.Mvc.Filters;
using OnlineBookStoreApp.Services;

namespace OnlineBookStoreApp.Filters
{
    public class RequestLoggingFilter : IAsyncActionFilter
    {
        private readonly IAppLogger _logger;

        public RequestLoggingFilter(IAppLogger logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            string url = context.HttpContext.Request.Path;
            string method = context.HttpContext.Request.Method;

            _logger.LogInfo($"Request Started | Method: {method} | URL: {url}");

            ActionExecutedContext resultContext = await next();

            int statusCode = resultContext.HttpContext.Response.StatusCode;

            _logger.LogInfo($"Request Completed | Method: {method} | URL: {url} | Status Code: {statusCode}");
        }
    }
}
