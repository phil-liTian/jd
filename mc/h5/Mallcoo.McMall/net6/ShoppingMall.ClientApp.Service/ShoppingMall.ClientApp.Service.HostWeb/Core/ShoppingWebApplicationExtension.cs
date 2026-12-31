using Mallcoo.Extensions.Actuator;
using Mallcoo.Extensions.Hosting.Enums;
using Mallcoo.Extensions.Hosting.Middlewares;
using Mallcoo.Extensions.Hosting;

namespace ShoppingMall.ClientApp.Service.HostWeb.Core
{
    public static class ShoppingWebApplicationExtension
    {
        public static WebApplication UseShoppingHandler(this WebApplication app)
        {

            app.Use(async delegate (HttpContext context, RequestDelegate next)
            {
                if (context?.Request == null)
                {
                    await next(context);
                }
                else
                {
                    var query = context.Request.Query;
                    if (query != null && query.TryGetValue("_mid", out var midValue)) {
                        long.TryParse(midValue, out long mallId);
                        var updatedQuery = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>(query.Count);

                        foreach (var kvp in query)
                        {
                            if (kvp.Key == "_mid")
                            {
                                // 替换 _mid 的值
                                updatedQuery[kvp.Key] = mallId.ToString();
                            }
                            else
                            {
                                // 保留其他参数不变
                                updatedQuery[kvp.Key] = kvp.Value;
                            }
                        }
                        var newQuery = new Microsoft.AspNetCore.Http.QueryCollection(updatedQuery);
                        // 重新设置请求的查询
                        context.Request.Query = newQuery;
                    }
                    

                    await next(context);
                }
            });
            return app;
        }
    }

}

