namespace ECommerce.Authentication
{
    public class CookieCreator(IHttpContextAccessor context)
    {
        private const string CookieName = "Access_Token";
        public void SetCookie(string token, bool remember)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = remember ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(3)
            };

            context.HttpContext!.Response.Cookies.Append(CookieName, token, options);
        }
        public void RemoveToken() 
        {
            context.HttpContext!.Response.Cookies.Delete(CookieName,
                new CookieOptions
                {
                    Path = "/"
                });
        }
    }
}
