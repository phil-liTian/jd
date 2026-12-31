using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CardVoucher.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ValidateInputAttribute : ActionFilterAttribute, IAuthorizationFilter
    {
        public bool EnableValidation { get; private set; }

        public ValidateInputAttribute(bool enableValidation)
        {
            EnableValidation = enableValidation;
        }

        public virtual void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException("filterContext");
            }

        }

    }
}
