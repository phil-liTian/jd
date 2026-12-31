using Newtonsoft.Json.Converters;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb
{
    /// <summary>
    /// 配置
    /// </summary>
    public static class WebApiConfig
    {
        /// <summary>
        /// Web API 配置和服务
        /// </summary>
        /// <param name="config"></param>
        public static void Register(HttpConfiguration config)
        {
            // 默认返回Json数据
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));
            config.Formatters.JsonFormatter.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";

            FilterConfig.RegisterGlobalFilters(config.Filters);

            // Web API 路由
            config.MapHttpAttributeRoutes();
            //config.Filters.Add(new CustomConfigurationAttribute());
            config.Filters.Add(new ExceptionProcessAttribute());

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
