using Newtonsoft.Json.Converters;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Areas.ParkV3
{
    //public class ParkV3AreaRegistration : AreaRegistration
    //{
    //    public override string AreaName
    //    {
    //        get
    //        {
    //            return "ParkV3";
    //        }
    //    }


    //    public override void RegisterArea(AreaRegistrationContext context)
    //    {
    //        context.MapRoute(
    //            name: "ParkV3_Default",
    //            url: "{mid}/ParkV3/{controller}/{action}/{id}",
    //            defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
    //        );

    //        //JSON时间格式化
    //        GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss" });
    //    }
    //}
}