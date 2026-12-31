using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Shop;
using Mc.Custom.Enum.Shop;
using Mc.Custom.MP.Repository.Base;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Shop
{
    public class ShopDiscountConfigRepository : LBaseRepository<ShopDiscountConfig>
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
        public async Task<ShopDiscountConfig> GetAsync(System.Linq.Expressions.Expression<Func<ShopDiscountConfig, bool>> filterExp)
        {
            var entity = await base.GetAsync(filterExp: filterExp);
            //根据当前时间转换状态
            if (entity != null)
            {
                var now = DateTime.Now;
                if (entity.StartTime > now)
                {
                    entity.Status = ShopDiscountConfigStatus.WatiActive;
                }
                else if (entity.EndTime < now)
                {
                    entity.Status = ShopDiscountConfigStatus.Invalid;
                }
            }
            return entity;
        }

        public async Task<List<ShopDiscountConfig>> GetListAsync(long mallId, long? ruleId = null, string ruleName = null, ShopDiscountConfigStatus? status = null, DateTime? startTime = null, DateTime? endTime = null)
        {
            var filter = BuildFilter(mallId, ruleId, ruleName, status);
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

        public async Task<Tuple<long, List<ShopDiscountConfig>>> GetPageListAsync(long mallId, long? ruleId = null, string ruleName = null, ShopDiscountConfigStatus? status = null, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = BuildFilter(mallId, ruleId, ruleName, status);
            var list = await base.GetListAsync(filter, limit: pageSize, skip: GetSkip(pageIndex, pageSize));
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
            var count = await base.CountAsync(filter);
            return new Tuple<long, List<ShopDiscountConfig>>(count, list);
        }

        public async Task ChangeStatusAsync(ShopDiscountConfig entity)
        {
            var updater = Update.Set(o => o.Status, entity.Status)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, DateTime.Now);
            await UpdateOneAsync(o => o.ID == entity.ID && o.MallID == entity.MallID, update: updater);
        }
    }
}
