using Microsoft.AspNetCore.Mvc.ModelBinding;
using ShoppingMall.CMS.Service.HostWeb.Core;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
    public class FromRouteAndQueryAttribute : Attribute, IModelNameProvider, IBindingSourceMetadata
    {
        public BindingSource BindingSource => BindingSource.Custom;

        public string Name { get; set; }

        public FromRouteAndQueryAttribute(string name = null)
        {
            Name = name;
        }
    }
}
