using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService.HostCore.Util
{
    public static class Config
    {
        public static readonly string SystemID = "MPUserIdentity.AuthService";
        public static readonly string SystemName = "后台用户身份验证服务";
        
        public static readonly string EnvironmentType = ConfigurationManager.AppSettings["EnvironmentType"];
        
    }
}
