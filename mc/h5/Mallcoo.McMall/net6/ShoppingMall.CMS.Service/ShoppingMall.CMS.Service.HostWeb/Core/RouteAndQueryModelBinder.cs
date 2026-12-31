using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;

namespace ShoppingMall.CMS.Service.HostWeb.Core
{
    public class RouteAndQueryModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var modelType = bindingContext.ModelType;
            var fieldName = bindingContext.FieldName;

            var routeValue = bindingContext.ActionContext.RouteData.Values[bindingContext.FieldName]?.ToString();
            var queryValue = bindingContext.HttpContext.Request.Query[bindingContext.FieldName].ToString();

            var value = routeValue ?? queryValue;

            if (value != null)
            {
                try
                {
                    var convertedValue = ConvertValue(value, modelType);
                    bindingContext.Result = ModelBindingResult.Success(convertedValue);
                }
                catch (Exception)
                {
                    bindingContext.ModelState.AddModelError(fieldName, $"Cannot convert value '{value}' to type '{modelType.Name}'.");
                    bindingContext.Result = ModelBindingResult.Failed();
                }
            }
            else
            {
                if (modelType == typeof(string))
                {
                    bindingContext.Result = ModelBindingResult.Success("");
                }
                else if (IsNullable(modelType))
                {
                    bindingContext.Result = ModelBindingResult.Success(null);
                }
                else
                {
                    bindingContext.Result = ModelBindingResult.Success(0);
                }
            }

            return Task.CompletedTask;

        }

        private bool IsNullable(Type type)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                return true;
            }
            return false;
        }

        private TypeCode GetTypeCode(Type type)
        {
            TypeCode typeCode;
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                Type underlyingType = Nullable.GetUnderlyingType(type);
                typeCode = Type.GetTypeCode(underlyingType);
            }
            else
            {
                typeCode = Type.GetTypeCode(type);
            }
            return typeCode;
        }

        private object ConvertValue(string value, Type type)

        {
            var targetType = GetTypeCode(type);
            if (targetType == TypeCode.String)
            {
                return value;
            }
            else if (targetType == TypeCode.Int32)
            {
                return int.Parse(value, CultureInfo.InvariantCulture);
            }
            else if (targetType == TypeCode.Int64)
            {
                return long.Parse(value, CultureInfo.InvariantCulture);
            }
            else
            {
                throw new InvalidOperationException($"Unsupported type: {type.Name}");
            }
        }
    }
}
