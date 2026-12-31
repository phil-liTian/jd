using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;

namespace Mc.Coupon.Weixin.MP.Repository
{
    /// <summary>
    /// 券规则管理异步仓储
    /// </summary>
    public class CardVoucherRuleRepoAsync : WxCouponBaseRepository_MongoAsync<CardVoucherRule, long>
    {
        public async Task<Tuple<List<CardVoucherRule>, long>> GetRuleListAsync(List<long> currentUserMallList, long mallID, string ruleID, string ruleNo, string ruleName, int? stockStatus, int pageIndex, int pageSize)
        {
            var filter = Filter.Empty;
            if (currentUserMallList != null && currentUserMallList.Count > 0)
            {
                filter = filter & Filter.In(x => x.MallID, currentUserMallList);
            }
            if (mallID > 0)
            {
                filter = filter & Filter.Eq(x => x.MallID, mallID);
            }
            if (!string.IsNullOrWhiteSpace(ruleID))
            {
                filter = Filter.And(filter, Filter.Eq(x => x.RuleID, ruleID));
            }
            if (!string.IsNullOrWhiteSpace(ruleNo))
            {
                filter = Filter.And(filter, Filter.Eq(x => x.RuleNo, ruleNo));
            }
            if (!string.IsNullOrWhiteSpace(ruleName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.RuleName.Contains(ruleName)));
            }
            if (stockStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(x => x.StockStatus, (WxStockStatus)stockStatus));
            }
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.CreateTime), skip: skip);
            return new Tuple<List<CardVoucherRule>, long>(dataList, count);
        }

        /// <summary>
        /// 券规则绑定商场
        /// </summary>
        /// <param name="id">券规则主键</param>
        /// <param name="mallId">商场id</param>
        /// <param name="mallName">商场名</param>
        /// <param name="userId">更新人ID</param>
        /// <param name="userName">更新人名称</param>
        /// <returns></returns>
        public async Task<bool> BindMall(long id, long mallId, string mallName, string mallLogo, long userId, string userName)
        {

            try
            {
                var filter = Filter.Eq(x => x.ID, id);
                var update = Update
                    .Set(x => x.MallID, mallId)
                    .Set(x => x.MallName, mallName)
                    .Set(x => x.MallLogo, mallLogo)
                    .Set(x => x.UpdateName, userName)
                    .Set(x => x.UpdatorID, userId)
                    .Set(x => x.UpdateTime, DateTime.Now);
                await UpdateOneAsync(filter, update);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 券模板自动补全
        /// </summary>
        /// <param name="name"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> RuleAutoComplete(string name, int limit)
        {
            var filter = Filter.Where(x => x.State == Enum.State.Normal);

            if (name != null && name != "")
            {
                filter &= Filter.Where(x => x.RuleName.Contains(name));
            }

            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo).Include(x => x.RuleName);

            return await GetListAsync(filter, projection, limit: limit);
        }

        /// <summary>
        /// 批量根据ID集合，获取其对应的券模板基础信息集合
        /// </summary>
        /// <param name="ids">券模板ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetBaseInfosByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo).Include(x => x.RuleName);

            return await GetListAsync(filter, projection);
        }
    }
}