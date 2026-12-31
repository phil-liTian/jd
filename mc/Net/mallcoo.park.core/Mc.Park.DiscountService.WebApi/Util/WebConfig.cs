using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.WebApi.Util
{
    public static class WebConfig
    {
        public static string SystemID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
        public static string SystemName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];
        public static string EnvironmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];


        public static string BIService =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["BIService"];
        public static string MedalService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MedalService"];
        public static string ApiSiteUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ApiSiteUrl"];
        public static string UserCenterService_Standard = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserCenterService_Standard"];
        public static string VipService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["VipService"];
        public static string CardVoucherService2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CardVoucherService2"];
        public static string CardVoucherService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CardVoucherService"];
        public static string CommonServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CommonServiceUrl"];
    }
    
}
