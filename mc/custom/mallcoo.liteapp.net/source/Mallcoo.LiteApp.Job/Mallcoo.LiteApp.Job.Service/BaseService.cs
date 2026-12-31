using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Job.Service
{
    public class BaseService
    {
        /// <summary>
        /// 初始化DB数据库的一些东西
        /// </summary>
        /// <param name="dic"></param>
        public static void InitDBConfig()
        {
            DBConfigHelp.Init();
        }

        protected async Task<string> GetAccessToken(string appId)
        {
            return await TokenUtils.GetMiniToken(appId);
            //return ConfigurationManager.AppSettings["TestAccessToken"] ?? "";//测试用，发布生产换成上边那句
        }
    }
}
