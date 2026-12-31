using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.WebApi.Util
{
    public static class Config
    {
        public static string SystemID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
        public static string SystemName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];
        public static string EnvironmentType=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
        public static string ApiSiteUrl=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ApiSiteUrl"];

        
    }
}
