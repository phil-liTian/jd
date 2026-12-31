using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 系统配置
    /// </summary>
    public class SystemConfigRepository : SystemConfigRepositoryAsync_Mongo<SystemConfig, string>
    {
        /// <summary>
        /// 获取系统配置的升级MallIDs
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetMallIDs()
        {
            List<long> result = new List<long>();
            string key = "UpdateMallIDs";
            int systemID = 6;
            var filter = Filter.Eq(nameof(SystemConfig.SystemID), systemID) & Filter.Eq(nameof(SystemConfig.ConfigKey), key);
            var resultData = await this.GetAsync(filter);
            if (resultData != null)
            {
                var mallidsStrings = resultData.ConfigValue.Split(',', '，');
                foreach (var item in mallidsStrings)
                {
                    long mallid = 0L;

                    if (Int64.TryParse(item, out mallid))
                    {
                        result.Add(mallid);
                    }
                }
            }
            return result;
        }
    }
}
