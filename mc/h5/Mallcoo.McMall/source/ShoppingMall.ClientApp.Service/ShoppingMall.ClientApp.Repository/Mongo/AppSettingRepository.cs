using Mallcoo.Lib.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// App配置信息
    /// </summary>
    public class AppSettingRepository : MallBaseRepository_Mongo<AppSetting, int>
    {
        /// <summary>
        /// 根据商场/商家Id获取实体
        /// </summary>
        /// <param name="pId">mallID, shopID等</param>
        /// <param name="category"></param>
        /// <returns></returns>
        public AppSetting GetByProjId(long pId, AppCategory category = AppCategory.MallApp)
        {
            return base.Get(x => x.Category == category && x.IDList.Contains(pId));
        }
    }
}
