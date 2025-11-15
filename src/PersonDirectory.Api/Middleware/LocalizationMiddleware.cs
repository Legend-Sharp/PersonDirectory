using System.Globalization;

namespace PersonDirectory.Api.Middleware;

public class LocalizationMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        var lang = context.Request.Headers.AcceptLanguage.FirstOrDefault();

        if (!string.IsNullOrEmpty(lang))
        {
            try
            {
                var culture = new CultureInfo(lang);
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
            }
            catch
            {
                // ignored
            }
        }

        await next(context);
    }
}