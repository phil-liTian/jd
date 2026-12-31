using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mallcoo.LiteApp.API.HostCore.App_Start
{
    public class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API 路由
            config.MapHttpAttributeRoutes();

            // 默认返回Json数据
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";

            config.Routes.MapHttpRoute(
             name: "DefaultApi",
             routeTemplate: "{controller}/{action}/{id}",
             defaults: new { id = RouteParameter.Optional }
         );
        }
    }
}
