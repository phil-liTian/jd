using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Shop;
using Mc.Custom.Enum.Shop;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Shop
{
    public class ShopDiscountConfigRepo : CustomBaseRepository_Mongo<ShopDiscountConfig, long>
    {
        public FilterDefinition<ShopDiscountConfig> BuildFilter(long mallId, long? ruleId = null, string ruleName = null, ShopDiscountConfigStatus? status = null, DateTime? startTime = null, DateTime? endTime = null)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.IsDel == false);
            if (ruleId.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ID == ruleId.Value));
            }
            if (!string.IsNullOrWhiteSpace(ruleName))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.RuleName, ruleName));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.Status, status.Value));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.StartTime <= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.EndTime >= endTime.Value));
            }
            return filter;
        }
        /// <summary>
        /// 查询当前生效的配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopDiscountConfig>> GetActiveListAsync(long mallId)
        {
            var now = DateTime.Now;
            var filter = BuildFilter(mallId, status: ShopDiscountConfigStatus.Active, startTime: now, endTime: now);
            var list = await base.GetListAsync(filter);
            //根据当前时间转换状态
            foreach (var item in list)
            {
                if (item.Status == ShopDiscountConfigStatus.Active)
                {
                    if (item.StartTime > now)
                    {
                        item.Status = ShopDiscountConfigStatus.WatiActive;
                    }
                    else if (item.EndTime < now)
                    {
                        item.Status = ShopDiscountConfigStatus.Invalid;
                    }
                }
            }
            return list;
        }

        public async Task<List<ShopDiscountConfig>> GetListAsync(long mallId, long? ruleId = null, string ruleName = null, ShopDiscountConfigStatus? status = null, DateTime? startTime = null, DateTime? endTime = null)
        {
            var filter = BuildFilter(mallId, ruleId, ruleName, status, startTime: startTime, endTime: endTime);
            var list = await base.GetListAsync(filter);

            //根据当前时间转换状态
            var now = DateTime.Now;
            foreach (var item in list)
            {
                if (item.Status == ShopDiscountConfigStatus.Active)
                {
                    if (item.StartTime > now)
                    {
                        item.Status = ShopDiscountConfigStatus.WatiActive;
                    }
                    else if (item.EndTime < now)
                    {
                        item.Status = ShopDiscountConfigStatus.Invalid;
                    }
                }
            }
            return list;
        }

    }
}
