using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ShoppingMall.CMS.Service.HostWeb.Core
{
    public class RouteAndQueryModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (context.Metadata.BindingSource != null &&
                context.Metadata.BindingSource == BindingSource.Custom)
            {
                return new BinderTypeModelBinder(typeof(RouteAndQueryModelBinder));
            }

            return null;
        }
    }
}
