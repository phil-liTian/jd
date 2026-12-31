using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    /// <summary>
    /// 积分兑换规则仓储
    /// </summary>
    public class PointExchangeRulesRepo : CustomBaseRepository_Mongo<PointExchangeRules, string>
    {
        /// <summary>
        /// 获取兑换规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<PointExchangeRules> Get(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var model = await base.GetAsync(filter);
            return model;
        }
    }
}
