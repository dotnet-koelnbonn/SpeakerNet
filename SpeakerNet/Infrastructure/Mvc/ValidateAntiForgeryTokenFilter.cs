using System.Collections.ObjectModel;
using System.Web.Mvc;

namespace SpeakerNet.Infrastructure.Mvc
{
    public class ValidateAntiForgeryTokenFilter : IAuthorizationFilter
    {
        static readonly Collection<string> ValidatingMethods = new Collection<string> { "POST", "DELETE", "PUT" };

        readonly ValidateAntiForgeryTokenAttribute validateAntiForgery = new ValidateAntiForgeryTokenAttribute();

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            var httpMethod = HttpRequestExtensions.GetHttpMethodOverride(filterContext.HttpContext.Request).ToUpperInvariant();
            if (httpMethod != "GET" && ValidatingMethods.Contains(httpMethod))
            {
                validateAntiForgery.OnAuthorization(filterContext);
            }
        }
    }
}
