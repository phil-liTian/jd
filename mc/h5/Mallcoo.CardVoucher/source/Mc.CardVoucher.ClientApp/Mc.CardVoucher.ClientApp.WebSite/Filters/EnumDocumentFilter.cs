using System.ComponentModel;
using System.Reflection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Mc.CardVoucher.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 设置枚举的描述
    /// </summary>
    public class SwaggerSchemaFilter : ISchemaFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="schema"></param>
        /// <param name="context"></param>
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type.IsEnum)
            {
                List<string> titleItems = new List<string>();
                foreach (var e in System.Enum.GetValues(context.Type))
                {
                    titleItems.Add($"{Convert.ChangeType(e, context.Type.GetEnumUnderlyingType())} = {System.Enum.GetName(context.Type, e)}，{GetDescription(context.Type, e)}");
                }

                schema.Description += $"<br/>{string.Join("<br/>", titleItems)}";
            }
        }

        /// <summary>
        /// 获取描述
        /// </summary>
        /// <param name="t"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string GetDescription(Type t, object value)
        {
            foreach (MemberInfo mInfo in t.GetMembers())
            {
                if (mInfo.Name == t.GetEnumName(value))
                {
                    foreach (Attribute attr in Attribute.GetCustomAttributes(mInfo))
                    {
                        if (attr.GetType() == typeof(DescriptionAttribute))
                        {
                            return ((DescriptionAttribute)attr).Description;
                        }
                    }
                }
            }
            return string.Empty;
        }
    }
}