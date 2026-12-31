using System.Collections;
using System.Collections.Concurrent;
using System.Net;
using System.Reflection;
using Mc.ClientUser.API.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Security.Application;
using ApiResponseModel = Mc.ClientUser.API.ContractModel.ResponseModel;

namespace Mc.ClientUser.API.HostCore.Filters
{
    /// <summary>
    /// 挂载于 BaseApiController；仅校验标记了 <see cref="SanitizeHtmlAttribute"/> 的字段/参数。
    /// 决策：属性级拒收 XSS（非全量 Body 清洗）；须 HtmlDecode 后再与 Sanitize 结果比较，避免编码绕过。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class SanitizeHtmlFilterAttribute : ActionFilterAttribute
    {
        private static readonly ConcurrentDictionary<Type, bool> TypeHasMarkedCache = new();
        private static readonly ConcurrentDictionary<Type, (PropertyInfo Property, SanitizeHtmlAttribute Attr)[]> MarkedStringPropsCache = new();
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> NestedPropsCache = new();

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (TryGetIllegalMessage(context, out var message))
            {
                context.Result = new OkObjectResult(new ApiResponseModel
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = message
                });
                return;
            }

            base.OnActionExecuting(context);
        }

        private static bool TryGetIllegalMessage(ActionExecutingContext context, out string message)
        {
            message = SanitizeHtmlAttribute.DefaultErrorMessage;

            if (context.ActionDescriptor is ControllerActionDescriptor actionDescriptor)
            {
                foreach (var parameter in actionDescriptor.MethodInfo.GetParameters())
                {
                    var attr = parameter.GetCustomAttribute<SanitizeHtmlAttribute>(inherit: true);
                    if (attr == null)
                    {
                        continue;
                    }

                    if (parameter.Name == null
                        || !context.ActionArguments.TryGetValue(parameter.Name, out var argValue)
                        || argValue is not string text
                        || string.IsNullOrEmpty(text))
                    {
                        continue;
                    }

                    if (!IsSafeHtml(text))
                    {
                        message = attr.GetErrorMessage();
                        return true;
                    }
                }
            }

            var visited = new HashSet<object>(ReferenceEqualityComparer.Instance);
            foreach (var argument in context.ActionArguments.Values)
            {
                if (TryGetIllegalMessage(argument, visited, out message))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryGetIllegalMessage(object obj, HashSet<object> visited, out string message)
        {
            message = SanitizeHtmlAttribute.DefaultErrorMessage;

            if (obj == null)
            {
                return false;
            }

            var type = obj.GetType();
            if (IsSimple(type))
            {
                return false;
            }

            if (!TypeHasMarked(type))
            {
                return false;
            }

            if (obj is IDictionary dictionary)
            {
                foreach (DictionaryEntry entry in dictionary)
                {
                    if (TryGetIllegalMessage(entry.Value, visited, out message))
                    {
                        return true;
                    }
                }

                return false;
            }

            if (obj is IEnumerable enumerable && obj is not string)
            {
                foreach (var item in enumerable)
                {
                    if (TryGetIllegalMessage(item, visited, out message))
                    {
                        return true;
                    }
                }

                return false;
            }

            if (!type.IsClass || !visited.Add(obj))
            {
                return false;
            }

            foreach (var (property, attr) in GetMarkedStringProps(type))
            {
                string value;
                try
                {
                    value = property.GetValue(obj) as string;
                }
                catch
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(value) && !IsSafeHtml(value))
                {
                    message = attr.GetErrorMessage();
                    return true;
                }
            }

            foreach (var property in GetNestedProps(type))
            {
                object nested;
                try
                {
                    nested = property.GetValue(obj);
                }
                catch
                {
                    continue;
                }

                if (TryGetIllegalMessage(nested, visited, out message))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TypeHasMarked(Type type)
        {
            return TypeHasMarkedCache.GetOrAdd(type, static t => AnalyzeTypeHasMarked(t, new HashSet<Type>()));
        }

        private static bool AnalyzeTypeHasMarked(Type type, HashSet<Type> visiting)
        {
            if (IsSimple(type))
            {
                return false;
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                return AnalyzeTypeHasMarked(Nullable.GetUnderlyingType(type), visiting);
            }

            if (!visiting.Add(type))
            {
                return false;
            }

            if (typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string))
            {
                if (type.IsArray)
                {
                    return AnalyzeTypeHasMarked(type.GetElementType(), visiting);
                }

                if (type.IsGenericType)
                {
                    foreach (var arg in type.GetGenericArguments())
                    {
                        if (AnalyzeTypeHasMarked(arg, visiting))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }

            if (!type.IsClass)
            {
                return false;
            }

            if (GetMarkedStringProps(type).Length > 0)
            {
                return true;
            }

            foreach (var property in GetNestedProps(type))
            {
                if (AnalyzeTypeHasMarked(property.PropertyType, visiting))
                {
                    return true;
                }
            }

            return false;
        }

        private static (PropertyInfo Property, SanitizeHtmlAttribute Attr)[] GetMarkedStringProps(Type type)
        {
            return MarkedStringPropsCache.GetOrAdd(type, static t =>
                t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                    .Where(p => p.CanRead
                                && p.GetIndexParameters().Length == 0
                                && p.PropertyType == typeof(string))
                    .Select(p => (Property: p, Attr: p.GetCustomAttribute<SanitizeHtmlAttribute>(inherit: true)))
                    .Where(x => x.Attr != null)
                    .ToArray());
        }

        private static PropertyInfo[] GetNestedProps(Type type)
        {
            return NestedPropsCache.GetOrAdd(type, static t =>
                t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                    .Where(p => p.CanRead
                                && p.GetIndexParameters().Length == 0
                                && p.PropertyType != typeof(string)
                                && !IsSimple(p.PropertyType))
                    .ToArray());
        }

        private static bool IsSimple(Type type)
        {
            return type == typeof(string)
                   || type.IsPrimitive
                   || type.IsEnum
                   || type == typeof(decimal)
                   || type == typeof(DateTime)
                   || type == typeof(DateTimeOffset)
                   || type == typeof(Guid)
                   || type == typeof(TimeSpan)
                   || type == typeof(object);
        }

        /// <summary>
        /// 与 XSSValidate 一致：HtmlDecode(GetSafeHtmlFragment(input)) 与原文比较，
        /// 避免实体编码 XSS 绕过；也不做静默改写入库。
        /// </summary>
        private static bool IsSafeHtml(string input)
        {
            var safe = Sanitizer.GetSafeHtmlFragment(input);
            var decoded = WebUtility.HtmlDecode(safe);
            return string.Equals(input, decoded, StringComparison.Ordinal);
        }
    }
}
