using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.MP.ContractModel.MP;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Repository
{
    /// <summary>
    /// 规则内容
    /// </summary>
    public class IncentiveAdvancedRuleRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveAdvancedRule, long>
    {
        #region 删除某一项投放
        /// <summary>
        /// 删除投放的抽奖或奖项
        /// </summary>
        /// <param name="id">高级规则ID</param>
        /// <param name="putID">投放ID货抽奖ID</param>
        /// <param name="updateID">更新人ID</param>
        /// <param name="updateName">更新人姓名</param>
        /// <param name="isLotteryOrCoupon">是抽奖还是奖券</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> DelByPutID(long id, long putID, long updateID, string updateName, bool isLotteryOrCoupon)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.ID), id);
            var update = Update.Set(nameof(IncentiveAdvancedRule.UpdateID), updateID).Set(nameof(IncentiveAdvancedRule.UpdateName), updateName).Set(nameof(IncentiveAdvancedRule.UpdateTime), DateTime.Now);
            if (isLotteryOrCoupon)
            {
                update = update.PullFilter(nameof(IncentiveAdvancedRule.JoinLotteryList), Builders<JoinLottery>.Filter.Eq(nameof(JoinLottery.BIID), putID));
            }
            else
            {
                update = update.PullFilter(nameof(IncentiveAdvancedRule.JoinCouponList), Builders<JoinCoupon>.Filter.Eq(nameof(JoinCoupon.PICMID), putID));
            }

            return await base.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 修改状态
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> ModifyStatus(long id, StateType statu)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.ID), id);
            var update = Update.Set(nameof(IncentiveAdvancedRule.State), statu);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion 

        #region 根据商场ID与基础规则ID查询

        /// <summary>
        /// 根据商场ID与基础规则ID查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetList_Async(long mallID, long ibrId)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.MallID), mallID) & Filter.Eq(nameof(IncentiveAdvancedRule.IBRID), ibrId) & Filter.Ne(nameof(IncentiveAdvancedRule.State), StateType.Deleted);
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.CreateTime);
            return await base.GetListAsync(filter: filter, sort: sort);
        }

        #endregion

        #region 根据集团ID与基础规则ID查询

        /// <summary>
        /// 根据集团ID与基础规则ID查询
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetListForGroup_Async(long groupID, long ibrId)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.GroupID), groupID)
                & Filter.Eq(nameof(IncentiveAdvancedRule.IBRID), ibrId)
                & Filter.Ne(nameof(IncentiveAdvancedRule.State), StateType.Deleted);
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.CreateTime);
            return await base.GetListAsync(filter: filter, sort: sort);
        }

        #endregion

        #region 修改库存初始投放信息
        /// <summary>
        /// 修改库存初始投放信息
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="couponList">卡券</param>
        /// <returns></returns>
        public async Task ModifyByID(long id, List<JoinCoupon> couponList)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.ID), id);
            var update = Update.Set(nameof(IncentiveAdvancedRule.JoinCouponList), couponList);

            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 修改参与名额
        /// <summary>
        /// 修改参与名额
        /// </summary>
        /// <param name="id">高级规则ID</param>
        /// <param name="addJoinCount">修改数量</param>
        /// <param name="hideJoinCount">隐藏参与名额（传值则修改，不传值不做修改）</param>
        /// <returns></returns>
        public async Task<bool> ModifyJoinCount(long id, int addJoinCount, bool? hideJoinCount = null)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.ID), id);
            if (addJoinCount < 0)
            {
                filter = filter & Filter.Gte(nameof(IncentiveAdvancedRule.StoreOverJoinCount), (0 - addJoinCount));
            }
            var update = Update.Inc(nameof(IncentiveAdvancedRule.JoinCount), addJoinCount)
                .Inc(nameof(IncentiveAdvancedRule.StoreOverJoinCount), addJoinCount)
                .Set(nameof(IncentiveAdvancedRule.State), StateType.Normal);

            //隐藏参与名额
            if (hideJoinCount.HasValue)
            {
                update = update.Set(x => x.HideJoinCount, hideJoinCount.Value);
            }

            var findModifyEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findModifyEn != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 修改 是否隐藏参与名额 配置
        /// </summary>
        /// <param name="id"></param>
        /// <param name="hideJoin"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task ModifyHideJoin(long id, bool hideJoin, long updateId, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.HideJoinCount, hideJoin)
                .Set(x => x.UpdateID, updateId).Set(x => x.UpdateName, updateName).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        #endregion

        #region 修改值
        /// <summary>
        /// 修改值
        /// </summary>
        /// <param name="entity">修改值</param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> ModifyAdvancedRule(IncentiveAdvancedRule entity)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.ID), entity.ID);
            var update = Update
                .Set(nameof(IncentiveAdvancedRule.ConsumeMoney), entity.ConsumeMoney)
                .Set(nameof(IncentiveAdvancedRule.ConsumeMoneyMax), entity.ConsumeMoneyMax)
                .Set(nameof(IncentiveAdvancedRule.ConsumeScore), entity.ConsumeScore)
                .Set(nameof(IncentiveAdvancedRule.ConsumeScoreMax), entity.ConsumeScoreMax)
                .Set(nameof(IncentiveAdvancedRule.ConsumeNumber), entity.ConsumeNumber)
                .Set(nameof(IncentiveAdvancedRule.ConsumeNumberMax), entity.ConsumeNumberMax)
                .Set(nameof(IncentiveAdvancedRule.IsAllCardType), entity.IsAllCardType)
                .Set(nameof(IncentiveAdvancedRule.IsSendCoupon), entity.IsSendCoupon)
                .Set(nameof(IncentiveAdvancedRule.IsSendLottery), entity.IsSendLottery)
                .Set(nameof(IncentiveAdvancedRule.IsSendScore), entity.IsSendScore)
                .Set(nameof(IncentiveAdvancedRule.IsSubtractScore), entity.IsSubtractScore)
                .Set(nameof(IncentiveAdvancedRule.JoinCardTypeList), entity.JoinCardTypeList)
                .Set(nameof(IncentiveAdvancedRule.JoinCount), entity.JoinCount)

                //隐藏参与名额
                .Set(nameof(IncentiveAdvancedRule.HideJoinCount), entity.HideJoinCount)

                .Set(nameof(IncentiveAdvancedRule.JoinCountLimit), entity.JoinCountLimit)
                .Set(nameof(IncentiveAdvancedRule.JoinCouponList), entity.JoinCouponList)
                .Set(nameof(IncentiveAdvancedRule.JoinLimitCount), entity.JoinLimitCount)
                .Set(nameof(IncentiveAdvancedRule.JoinLotteryList), entity.JoinLotteryList)
                .Set(nameof(IncentiveAdvancedRule.Name), entity.Name)
                .Set(nameof(IncentiveAdvancedRule.JoinActivityTicket), entity.JoinActivityTicket)
                .Set(nameof(IncentiveAdvancedRule.ReceiveLimit), entity.ReceiveLimit)
                .Set(nameof(IncentiveAdvancedRule.ReceiveLimitCount), entity.ReceiveLimitCount)
                .Set(nameof(IncentiveAdvancedRule.SendScore), entity.SendScore)
                .Set(nameof(IncentiveAdvancedRule.StoreOverJoinCount), entity.StoreOverJoinCount)
                .Set(nameof(IncentiveAdvancedRule.SubtractScore), entity.SubtractScore)
                .Set(nameof(IncentiveAdvancedRule.Rank), entity.Rank)
                .Set(nameof(IncentiveAdvancedRule.UpdateID), entity.UpdateID)
                .Set(nameof(IncentiveAdvancedRule.UpdateName), entity.UpdateName)
                .Set(nameof(IncentiveAdvancedRule.State), StateType.Normal)
                .Set(nameof(IncentiveAdvancedRule.UpdateTime), entity.UpdateTime);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改权重
        /// <summary>
        /// 修改权重
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task<IncentiveAdvancedRule> ModifyRank(IaRuleUpdateRankParam request, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == request.IARID);
            if (request.MGroupID > 0)
            {
                filter &= Filter.Where(x => x.GroupID == request.MGroupID);
            }
            else
            {
                filter &= Filter.Where(x => x.MallID == request.MallID);
            }

            var update = Update.Set(x => x.Rank, request.Rank)
                .Set(x => x.UpdateID, updateID).Set(x => x.UpdateName, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 根据基础规则ID查询是否还有高级规则信息
        /// <summary>
        /// 根据商场ID与基础规则ID查询高级规则信息
        /// </summary>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<long> GetCountByBaseRuleID(long ibrId)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.IBRID), ibrId)
                & Filter.Eq(nameof(IncentiveAdvancedRule.State), StateType.Normal);
            return await base.CountAsync(filter: filter, readPreference: ReadPreference.Primary);
        }
        #endregion

        #region 根据基础规则ID查询高级规则信息
        /// <summary>
        /// 根据基础规则ID查询高级规则信息
        /// </summary>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetByBaseRuleID(long ibrId)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.IBRID), ibrId) & Filter.Or(Filter.Eq(nameof(IncentiveAdvancedRule.State), StateType.Normal), Filter.Eq(nameof(IncentiveAdvancedRule.State), StateType.Draft));
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 根据基础规则ID查询高级规则信息【包含删除】
        /// </summary>
        /// <param name="ibrId">基础规则ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetAllByBaseRuleID(long ibrId)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.IBRID), ibrId);
            return await base.GetListAsync(filter);
        }
        #endregion


        #region 根据ID修改抽奖不选中或券不选中
        /// <summary>
        /// 根据ID修改抽奖不选中或券不选中
        /// </summary>
        /// <param name="id">高级规则ID</param>
        /// <param name="isLottery">是否是抽奖</param>
        /// <returns></returns>
        public async Task ModifyIsCheck(long id, bool isLottery = true)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.ID), id);
            if (isLottery)
            {
                var update = Update.Set(nameof(IncentiveAdvancedRule.IsSendLottery), false);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
            else
            {
                var update = Update.Set(nameof(IncentiveAdvancedRule.IsSendCoupon), false);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
        }
        #endregion

        #region 删除高级规则
        /// <summary>
        /// 删除高级规则
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="ruleId">基础规则ID</param>
        /// <returns></returns>
        public async Task DelSenior(long mallId, long ruleId)
        {
            var filter = Filter.Eq(nameof(IncentiveAdvancedRule.MallID), mallId) & Filter.Eq(nameof(IncentiveAdvancedRule.IBRID), ruleId);
            await base.FindOneAndDeleteAsync(filter: filter);
        }
        #endregion

        #region 根据ID集合获取对应高级规则基本信息
        /// <summary>
        /// 根据ID集合获取对应高级规则基本信息
        /// </summary>
        /// <param name="ids">满赠高级规则ID集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveAdvancedRule>> GetBaseInfoByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID)
                .Include(x => x.Name);

            return await GetListAsync(filter, projection);
        }
        #endregion

    }
}
