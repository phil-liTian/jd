using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.API.Repository.WxCoupon
{
    public class CardVoucherRuleRepoAsync : WxCouponBaseRepository_MongoAsync<CardVoucherRule, long>
    {
        /// <summary>
        /// 获取所有商场下的券规则
        /// </summary>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetHasMallRule(long mallId, string ruleNo)
        {
            var filter = Filter.Gt(x => x.MallID, 0);
            if (mallId > 0)
            {
                filter = filter & Filter.Eq(x => x.MallID, mallId);
            }
            if (!string.IsNullOrWhiteSpace(ruleNo))
            {
                filter = filter & Filter.Eq(x => x.RuleNo, ruleNo);
            }
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 获取商场所有未停止的券规则id
        /// </summary>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetNotStopVoucherRule(long mallId)
        {
            var filter = Filter.Eq(x => x.MallID, mallId);
            filter = filter & Filter.Ne(x => x.StockStatus, WxStockStatus.stoped);
            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo);
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 券中心获取券批次分页列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<long, List<CardVoucherRule>>> GetPageListAsync(long mallID, string name, string platformRuleNo, bool IsOnlyValidData, int pageSize, int pageIndex)
        {
            var filter = GetFilter(mallID, name, platformRuleNo, IsOnlyValidData);
            var limit = pageSize;
            var skip = (pageIndex - 1) * pageSize;
            var totalCount = await CountAsync(filter);
            var ruleList = await GetListAsync(filter, limit: limit, skip: skip);
            return new Tuple<long, List<CardVoucherRule>>(totalCount, ruleList);
        }

        /// <summary>
        /// 券中心获取券批次分页列表前先获取微信批次ID
        /// </summary>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetPageListStockIdAsync(long mallID, string name, string ruleNo, int pageSize, int pageIndex)
        {
            var filter = GetFilter(mallID, name, ruleNo, true);
            var limit = pageSize;
            var skip = (pageIndex - 1) * pageSize;
            var projection = Projection.Include(x => x.RuleNo);
            var ruleList = await GetListAsync(filter, projection: projection, limit: limit, skip: skip);
            return ruleList;
        }

        public async Task<CardVoucherRule> GetRuleByIdAsync(long id, string ruleNo)
        {
            if (id > 0)
            {
                return await GetAsync(id);
            }
            if (!string.IsNullOrWhiteSpace(ruleNo))
            {
                return await GetAsync(x => x.RuleNo == ruleNo);
            }
            //参数都没传就返回空
            return null;
        }

        /// <summary>
        /// 组装查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="ruleNo"></param>
        /// <returns></returns>
        public FilterDefinition<CardVoucherRule> GetFilter(long mallID, string name, string platformRuleNo, bool IsOnlyValidData)
        {
            var filter = Filter.Eq(a => a.MallID, mallID);
            filter = filter & Filter.Where(x => x.State == Enum.State.Normal);
            if (IsOnlyValidData)
            {
                filter = filter & Filter.Where(x => x.StockStatus == Enum.WxCoupon.WxStockStatus.running && x.StoreOverCount > 0);
            }
            if (!string.IsNullOrWhiteSpace(name))
            {
                filter = filter & Filter.Where(x => x.RuleName.Contains(name));
            }
            if (!string.IsNullOrWhiteSpace(platformRuleNo))
            {
                //券中心查询传来的platformRuleNo 对应微信渠道券的RuleId
                filter = filter & Filter.Eq(x => x.RuleID, platformRuleNo);
            }
            return filter;
        }

        public async Task<List<CardVoucherRule>> GetListByIdsAsync(IEnumerable<long> ids)
        {
            return await GetListAsync(Filter.In(x => x.ID, ids));
        }
        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="shopList"></param>
        /// <param name="merchants"></param>
        /// <returns></returns>
        public async Task UpdateShop(long id, List<JoinShop> shopList, List<string> merchants)
        {
            var filter = Filter.Eq(xd => xd.ID, id);
            var update = Update.Set(x => x.JoinShopList, shopList)
                .Set(x => x.Merchants, merchants);
            await UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 更新商户版本号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="versionId"></param>
        /// <returns></returns>
        public async Task UpdateVersionId(long id, long versionId)
        {
            await UpdateOneAsync(Filter.Eq(x => x.ID, id), Update.Set(x => x.VersionId, versionId));
        }

        /// <summary>
        /// 更新券模板信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="versionId"></param>
        /// <returns></returns>
        public async Task UpdateRule(CardVoucherRule newRule, CardVoucherRule oldRule)
        {
            //更新券规则 (目前只更新以下关键信息)
            var changeAccount = newRule.StoreCount - oldRule.StoreCount;
            var filter = Filter.Eq(x => x.ID, oldRule.ID);
            var update = Update.Set(x => x.StoreCount, newRule.StoreCount)
                .Set(x => x.StoreOverCount, oldRule.StoreOverCount + changeAccount)
                .Set(x => x.DistributedCoupons, newRule.DistributedCoupons)
                .Set(x => x.StockStatus, newRule.StockStatus)
                .Set(x => x.MaxAmount, newRule.MaxAmount)
                .Set(x => x.StockEntity, newRule.StockEntity)
                .Set(x => x.UpdateTime, newRule.UpdateTime)
                .Set(x => x.UpdatorID, newRule.UpdatorID)
                .Set(x => x.UpdateName, newRule.UpdateName);
            await UpdateOneAsync(filter: filter, update: update);
        }
    }
}