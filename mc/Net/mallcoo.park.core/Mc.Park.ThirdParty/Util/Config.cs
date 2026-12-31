using Mc.Park.Entity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty.Util
{
    public static class Config
    {

        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return RepositoryContainer.Resolve<IConfiguration>()["EnvironmentType"];
            }
        }

        /// <summary>
        /// http服务
        /// </summary>
        public static string _3rdHttp
        {
            get
            {
                return EnvironmentType.Equals("2") ? "http://3rdHttp.service.mallcoo.cn/" : "http://3rdHttp.service-t.mallcoo.cn/";
            }
        }

        /// <summary>
        /// 车场前端地址
        /// </summary>
        public static string Park_WebSiteUrl
        {
            get
            {
                return EnvironmentType.Equals("2") ? "https://m.mallcoo.cn/a/parking/" : "https://m-t.mallcoo.cn/a/parking/";
            }
        }
    }
}
