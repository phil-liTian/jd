using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniqueCode.Client
{
    public static class WebConfig
    {
        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static readonly string SiteDomain_UniqueCodeService = ConfigurationManager.AppSettings["SiteDomain_UniqueCodeService"].ToString();
    }
}
