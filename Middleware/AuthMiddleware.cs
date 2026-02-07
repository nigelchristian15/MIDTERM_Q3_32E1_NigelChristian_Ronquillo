using System.Text;

namespace MIDTERM_Q3.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Missing Authorization Header");
                return;
            }

            var authHeader = context.Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(authHeader))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Authorization Header is Empty");
                return;
            }

            try
            {
                var decodedBytes = Convert.FromBase64String(authHeader);
                var decodedText = Encoding.UTF8.GetString(decodedBytes);

                if (!decodedText.Contains(":"))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid Authorization Format");
                    return;
                }

                await _next(context);
            }
            catch
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Authorization must be Base64 Encoded");
            }
        }
    }
}
