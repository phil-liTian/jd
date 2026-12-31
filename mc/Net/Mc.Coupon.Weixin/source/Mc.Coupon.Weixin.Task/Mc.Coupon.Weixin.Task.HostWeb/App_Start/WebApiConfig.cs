using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Mc.Coupon.Weixin.Task.HostWeb
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API 配置和服务

            // Web API 路由
            config.MapHttpAttributeRoutes();

            // 默认返回Json数据
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
        }
    }
}
