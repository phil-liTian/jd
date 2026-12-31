using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity.MiniApp.jd;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(JdMiniAppConfigRepository))]
    public  class JdMiniAppConfigRepository : LiteAppBaseRepository_Mongo<JdMiniAppConfig, long>
    {

        /// <summary>
        /// 获取微信小程序配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public Task<JdMiniAppConfig> GetJdMiniAppConfig(long mallId, string appId)
        {
            var filter = Filter.Eq(nameof(JdMiniAppConfig.AppID), appId)
            & Filter.Eq(nameof(JdMiniAppConfig.MallID), mallId)
            & Filter.Eq(nameof(JdMiniAppConfig.Status), Status.Normal);
            return this.GetAsync(filter);
        }
    }
}
