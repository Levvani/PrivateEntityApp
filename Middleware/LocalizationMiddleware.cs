using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace PrivateEntityApp.Middleware
{
    public class LocalizationMiddleware
    {
        private readonly RequestDelegate _next;
        
        public LocalizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            var acceptLanguage = context.Request.Headers["Accept-Language"].ToString();
            
            if (!string.IsNullOrEmpty(acceptLanguage))
            {
                var language = acceptLanguage.Split(',').First().Trim();
                var culture = new CultureInfo(language);
                
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
            }
            
            await _next(context);
        }
    }
}