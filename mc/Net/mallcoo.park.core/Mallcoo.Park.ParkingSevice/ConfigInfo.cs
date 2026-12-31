using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Park.ParkingSevice
{
    public static class ConfigInfo
    {
        public static readonly int EnvironmentType = string.IsNullOrEmpty(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"]) ? 0 :
           int.Parse( Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"]);
    }
}
