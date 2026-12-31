using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong;
using Mc.CardVoucher.ContractModel.DTO.MP.ShopBestowal;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 卡券模板信息-异步仓储
    /// </summary>
    public class CardVoucherRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CardVoucherRule, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(CardVoucherRule);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 分页查询

        ///// <summary>
        ///// 分页查询
        ///// </summary>
        ///// <param name="cvr">卡券模板信息实体</param>
        ///// <param name="createTimeBegin">创建时间[开始]</param>
        ///// <param name="createTimeEnd">创建时间[结束]</param>
        ///// <param name="pageSize">数量</param>
        ///// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        ///// <returns></returns>
        //public async Task<Tuple<List<CardVoucherRule>, long>> GetPageList(CardVoucherRule cvr, DateTime createTimeBegin, DateTime createTimeEnd, int pageSize = 10, long minID = 0)
        //{
        //    //取得查询条件
        //    var filter = GetSelectWhere(cvr, createTimeBegin, createTimeEnd);
        //    //查询当前条件下数据的数量
        //    long count = await this.CountAsync(filter: filter);

        //    #region 补充查询条件

        //    if (minID == 0)
        //    {
        //        filter = Filter.And(filter, Filter.Gt(nameof(CardVoucherRule.ID), minID));
        //    }
        //    else if (minID > 0)
        //    {
        //        filter = Filter.And(filter, Filter.Lt(nameof(CardVoucherRule.ID), minID));
        //    }

        //    #endregion

        //    var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID));

        //    return new Tuple<List<CardVoucherRule>, long>(dataList, count);
        //}

        ///// <summary>
        ///// 分页查询
        ///// </summary>
        ///// <param name="cvr">卡券模板信息实体</param>
        ///// <param name="createTimeBegin">创建时间[开始]</param>
        ///// <param name="createTimeEnd">创建时间[结束]</param>
        ///// <param name="checkStatList">卡券状态</param>
        ///// <param name="pageSize">数量</param>
        ///// <param name="pageIndex">页数</param>
        ///// <param name="shopID">商户</param>am>
        ///// <param name="isStock">是否判断库存大于0</param>
        ///// <returns></returns>
        //public async Task<Tuple<List<CardVoucherRule>, long>> GetPageList(CardVoucherRule cvr, DateTime createTimeBegin, DateTime createTimeEnd, CheckState[] checkStatList, int pageSize = 10, int pageIndex = 1, long? shopID = 0, bool isStock = false)
        //{
        //    //取得查询条件
        //    var filter = GetSelectWhere(cvr, createTimeBegin, createTimeEnd, checkStatList, shopID, isStock);
        //    //查询当前条件下数据的数量
        //    long count = await this.CountAsync(filter: filter);
        //    //跳过的数量
        //    int skip = (pageIndex - 1) * pageSize;

        //    var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);

        //    return new Tuple<List<CardVoucherRule>, long>(dataList, count);
        //}

        /// <summary>
        /// 分页查询【应该废弃了吧】
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="checkStatList">卡券状态</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="shopID">商户</param>am>
        /// <param name="isStock">是否判断库存大于0</param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherRuleResponse>, long>> GetPageList2(CardVoucherRule cvr, List<CardVoucherType> typeList, DateTime createTimeBegin, DateTime createTimeEnd, CheckState[] checkStatList, int pageSize = 10, int pageIndex = 1, long? shopID = 0, bool isStock = false)
        {
            //取得查询条件
            var filter = GetSelectWhere2(cvr, typeList, createTimeBegin, createTimeEnd, checkStatList, shopID, isStock);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);

            var cardvoucherRuleList = new List<CardVoucherRuleResponse>();

            if (dataList != null && dataList.Count > 0)
            {
                CardVoucherRuleResponse cardVoucherRule;
                foreach (var item in dataList)
                {
                    cardVoucherRule = new CardVoucherRuleResponse();
                    cardVoucherRule.MallID = item.MallID;
                    cardVoucherRule.DelayEffectiveDays = item.DelayEffectiveDays;
                    cardVoucherRule.DelayEffectiveTime = item.DelayEffectiveTime;
                    cardVoucherRule.EffectiveDays = item.EffectiveDays;
                    cardVoucherRule.EffectiveTime = item.EffectiveTime;
                    cardVoucherRule.FixedDateBegin = item.FixedDateBegin;
                    cardVoucherRule.FixedDateEnd = item.FixedDateEnd;
                    cardVoucherRule.ID = item.ID;
                    cardVoucherRule.IndateType = item.IndateType;
                    cardVoucherRule.DateCycleType = item.DateCycleType;
                    cardVoucherRule.IsThirdVCode = item.IsThirdVCode;
                    cardVoucherRule.JoinShopList = item.JoinShopList;
                    cardVoucherRule.IsPwdForVerify = item.IsPwdForVerify;
                    cardVoucherRule.CoverImage = item.CoverImage;
                    cardVoucherRule.Name = item.Name;
                    cardVoucherRule.RuleNo = item.RuleNo;
                    if (item.Verification == VerificationType.ShopVerification)
                    {
                        cardVoucherRule.MallOrShopName = "商家";
                        cardVoucherRule.ShopIDList = (item.JoinShopList != null && item.JoinShopList.Count > 0) ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>();
                        var shopNameList = (item.JoinShopList != null && item.JoinShopList.Count > 0) ? item.JoinShopList.Select(o => o.Name).ToList() : new List<string>();
                        if (shopNameList.Count > 0)
                            cardVoucherRule.ShopNameList = string.Join(",", shopNameList);
                    }
                    else
                    {
                        cardVoucherRule.MallOrShopName = "商场";
                    }
                    cardVoucherRule.StoreCount = item.StoreCount;
                    cardVoucherRule.StoreOverCount = item.StoreOverCount;
                    cardVoucherRule.Subtitle = item.Subtitle;
                    cardVoucherRule.Type = item.Type;
                    cardVoucherRule.TypeName = item.Type.Description();
                    cardVoucherRule.UpdateName = item.UpdateName;
                    cardVoucherRule.UpdateTime = item.UpdateTime;
                    cardVoucherRule.Verification = item.Verification;
                    cardVoucherRule.WXCheckState = item.WXCheckState;
                    cardVoucherRule.StatuName = item.WXCheckState.Description();
                    cardvoucherRuleList.Add(cardVoucherRule);

                }
            }

            return new Tuple<List<CardVoucherRuleResponse>, long>(cardvoucherRuleList, count);
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="checkStatList">卡券状态</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="joinShopID">适用商户</param>am>
        /// <param name="isStock">是否判断库存大于0</param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherRule>, long>> GetPageList3(CardVoucherRule cvr, DateTime createTimeBegin
            , DateTime createTimeEnd, CheckState[] checkStatList, int pageSize = 10, int pageIndex = 1
            , long? joinShopID = 0, bool isStock = false, bool isPWDVer = false, bool isThirdVCode = false
            , ContractModel.BlevelType blevelType = ContractModel.BlevelType.None, DateTime updateTimeBegin = default(DateTime), DateTime updateTimeEnd = default(DateTime))
        {
            //取得查询条件
            var filter = GetSelectWhere3(cvr, createTimeBegin, createTimeEnd, checkStatList, joinShopID, isStock, isPWDVer, isThirdVCode, blevelType, updateTimeBegin, updateTimeEnd);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.CreateTime), skip: skip);

            return new Tuple<List<CardVoucherRule>, long>(dataList, count);
        }

        #endregion

        #region 查询最大的卡券模板编号

        #region 查询最大的卡券模板编号【商场】
        /// <summary>
        /// 查询最大的卡券模板编号【商场】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<string> GetByMaxRuleNo_Mall(long mallID)
        {
            /**
             * 以下情况都使用商场的编号规则
             * 1. 商场自建
             * 2. 集团分配至商场
             * 3. 商户赠与商场
             */
            var filter1 = Filter.Where(x => x.MallID == mallID && x.LevelType == LevelType.Mall && x.CreateLevelType == CreateLevelType.OneSelf);
            var filter2 = Filter.Where(x => x.MallID == mallID && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution);
            var filter3 = Filter.Where(x => x.MallID == mallID && x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.Distribution);
            var filter = Filter.Or(filter1, filter2, filter3);

            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo);
            var data = await this.GetAsync(filter: filter, sort: Sort.Descending(j => j.ID));
            return data?.RuleNo;
        }

        #endregion

        #region 查询最大的卡券模板编号【集团】

        /// <summary>
        /// 查询最大的卡券模板编号【集团】
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <returns></returns>
        public async Task<string> GetByMaxRuleNo_Group(long groupID)
        {
            var filter = Filter.Where(x => x.GroupID == groupID && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.OneSelf);
            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo);
            var data = await this.GetAsync(filter: filter, sort: Sort.Descending(j => j.ID));
            return data?.RuleNo;
        }

        #endregion

        #region 查询最大的卡券模板编号【商户】
        /// <summary>
        /// 查询最大的卡券模板编号【商户】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<string> GetByMaxRuleNo_Shop(long mallID, long shopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID && x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.OneSelf);
            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo);
            var data = await this.GetAsync(filter: filter, sort: Sort.Descending(j => j.ID));
            return data?.RuleNo;
        }

        #endregion

        #endregion

        #region 获取卡券模板信息

        #region 根据卡券模板ID集合查询

        /// <summary>
        /// 根据卡券模板ID集合查询
        /// </summary>
        /// <param name="idList">卡券模板ID集合</param>
        /// <returns></returns>
        public Task<List<CardVoucherRule>> GetListByIDList(List<long> idList)
        {
            return this.GetListAsync(x => idList.Contains(x.ID));
        }

        #endregion

        /// <summary>
        /// 获取卡券模板信息
        /// </summary>
        /// <param name="cvrID">卡券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByCVRIDAndMallID(long cvrID, long mallID, long groupID = 0, long shopID = 0)
        {
            var filter = GetCVRByMallIDFilter(new List<long>() { cvrID }, mallID, groupID, shopID);
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 获取卡券模板信息集合
        /// </summary>
        /// <param name="cvrIDs">卡券模板ID集合</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Task<List<CardVoucherRule>> GetListByCVRIDAndMallID(IEnumerable<long> cvrIDs, long mallID, long groupID = 0, long shopID = 0)
        {
            var filter = GetCVRByMallIDFilter(cvrIDs, mallID, groupID, shopID);
            return this.GetListAsync(filter);
        }

        /// <summary>
        /// 根据指定ID集合和其所属方身份查询对应券模板集合
        /// </summary>
        /// <param name="cvrIDs"></param>
        /// <param name="mallID"></param>
        /// <param name="groupID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherRule> GetCVRByMallIDFilter(IEnumerable<long> cvrIDs, long mallID, long groupID = 0, long shopID = 0)
        {
            var filter = Filter.Where(x => cvrIDs.Contains(x.ID));
            if (mallID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID == groupID));
            }

            if (shopID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopID == shopID));
            }

            return filter;
        }


        /// <summary>
        /// 获取卡券模板信息
        /// </summary>
        /// <param name="ruleNo">卡券模板编号</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByRuleNo(long mallID, long groupoID, string ruleNO)
        {
            var filter = Filter.Where(x => x.RuleNo == ruleNO);
            if (mallID > 0)
            {
                filter &= Filter.Where(x => x.MallID == mallID);
            }
            if (groupoID > 0)
            {
                filter &= Filter.Where(x => x.GroupID == groupoID);
            }
            return this.GetAsync(filter);
        }
        #endregion

        #region 修改模板信息

        /// <summary>
        /// 修改模板信息[修改状态不能用此方法]
        /// </summary>
        /// <param name="id">要修改的数据ID，日志中心使用</param>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="contentAfter">获取修改之前的数据</param>
        /// <param name="isPutIn">是否已投放（true：已投放）</param>
        /// <returns></returns>
        [Mallcoo.BzLog.AOP.BzLogAdviceAsync(BzType = Entity.Util.BZ_LOG_TYPE, ConnName = CONNECTION_NAME, DBName = DB_NAME, EntityName = Entity.Util.ENTITY_NAMESPACE_DOT + nameof(CardVoucherRule))]
        public async System.Threading.Tasks.Task<CardVoucherRule> Modify(long id, CardVoucherRule cvr, CardVoucherRule contentAfter, bool isPutIn)
        {
            if (cvr.ID > 0)
            {
                UpdateDefinition<CardVoucherRule> update = Update
                .Set(nameof(CardVoucherRule.UpdateID), cvr.UpdateID)
                .Set(nameof(CardVoucherRule.UpdateName), cvr.UpdateName)
                .Set(nameof(CardVoucherRule.UpdateTime), cvr.UpdateTime)
                .Set(nameof(CardVoucherRule.BusineServiceList), cvr.BusineServiceList)
                .Set(nameof(CardVoucherRule.ConsumerHotline), cvr.ConsumerHotline)
                .Set(nameof(CardVoucherRule.CoverImage), cvr.CoverImage)
                .Set(nameof(CardVoucherRule.DelayEffectiveDays), cvr.DelayEffectiveDays)
                .Set(nameof(CardVoucherRule.DelayEffectiveTime), cvr.DelayEffectiveTime)
                .Set(nameof(CardVoucherRule.EffectiveDays), cvr.EffectiveDays)
                .Set(nameof(CardVoucherRule.EffectiveTime), cvr.EffectiveTime)
                .Set(nameof(CardVoucherRule.DateCycleType), cvr.DateCycleType)
                .Set(nameof(CardVoucherRule.Desc), cvr.Desc)
                .Set(nameof(CardVoucherRule.SingleCosts), cvr.SingleCosts)
                .Set(nameof(CardVoucherRule.Subsidy), cvr.Subsidy)
                .Set(nameof(CardVoucherRule.IsCompensation), cvr.IsCompensation)
                .Set(nameof(CardVoucherRule.IsCompenScale), cvr.IsCompenScale)
                .Set(nameof(CardVoucherRule.IsDonation), cvr.IsDonation)
                .Set(nameof(CardVoucherRule.DonationCount), cvr.DonationCount)
                .Set(nameof(CardVoucherRule.Deductible), cvr.Deductible)
                .Set(nameof(CardVoucherRule.EntranceList), cvr.EntranceList)
                .Set(nameof(CardVoucherRule.FixedDateBegin), cvr.FixedDateBegin)
                .Set(nameof(CardVoucherRule.FixedDateEnd), cvr.FixedDateEnd)
                .Set(nameof(CardVoucherRule.GraphicDescList), cvr.GraphicDescList)
                .Set(nameof(CardVoucherRule.InsteadMoney), cvr.InsteadMoney)
                .Set(nameof(CardVoucherRule.InsteadTime), cvr.InsteadTime)
                .Set(nameof(CardVoucherRule.IsDonationUser), cvr.IsDonationUser)
                .Set(nameof(CardVoucherRule.IsPwdForVerify), cvr.IsPwdForVerify)
                .Set(nameof(CardVoucherRule.IsShareLQLink), cvr.IsShareLQLink)
                .Set(nameof(CardVoucherRule.IsThirdVCode), cvr.IsThirdVCode)
                .Set(nameof(CardVoucherRule.JoinMallList), cvr.JoinMallList)
                .Set(nameof(CardVoucherRule.JoinShopList), cvr.JoinShopList)
                .Set(nameof(CardVoucherRule.OperationTips), cvr.OperationTips)
                .Set(nameof(CardVoucherRule.PartTimeList), cvr.PartTimeList)
                .Set(nameof(CardVoucherRule.Subtitle), cvr.Subtitle)
                .Set(nameof(CardVoucherRule.UseDesc), cvr.UseDesc)

                .Set(nameof(CardVoucherRule.DPTList), cvr.DPTList)

                .Set(nameof(CardVoucherRule.IsAllApplyBusiness), cvr.IsAllApplyBusiness)
                .Set(nameof(CardVoucherRule.ApplyChannelList), cvr.ApplyChannelList)

                .Set(nameof(CardVoucherRule.IndateType), cvr.IndateType)
                //加入其它的字段 ReduceMoney DiscountAmount ExchangeInfo YouHuiInfo
                .Set(nameof(CardVoucherRule.ReduceMoney), cvr.ReduceMoney)
                .Set(nameof(CardVoucherRule.DiscountAmount), cvr.DiscountAmount)
                .Set(nameof(CardVoucherRule.YouHuiInfo), cvr.YouHuiInfo)
                .Set(nameof(CardVoucherRule.ExchangeInfo), cvr.ExchangeInfo)

                .Set(nameof(CardVoucherRule.MallLogo), cvr.MallLogo)

                .Set(nameof(CardVoucherRule.IsUseDist), cvr.IsUseDist)
                .Set(nameof(CardVoucherRule.DistKM), cvr.DistKM)

                .Set(nameof(CardVoucherRule.IsExpireMsg), cvr.IsExpireMsg)
                .Set(nameof(CardVoucherRule.ExpireMsgTime), cvr.ExpireMsgTime)

                .Set(nameof(CardVoucherRule.JumpButton), cvr.JumpButton);



                //新增逻辑：当券还未投放的时候，可以允许一下几个字段的修改
                if (!isPutIn)
                {
                    //此处不再做name和verification得到校验，前面已经校验
                    update = update.Set(nameof(CardVoucherRule.Name), cvr.Name).Set(nameof(CardVoucherRule.Verification), cvr.Verification);
                }


                if (cvr.ShowType != CouponShowType.None)
                {
                    update = update.Set(nameof(CardVoucherRule.ShowType), cvr.ShowType);
                }

                if (contentAfter == null)
                {
                    return null;
                }

                //修改数据
                CardVoucherRule newRule = await this.FindOneAndUpdateAsync(p => p.ID == cvr.ID && p.Type == cvr.Type && p.MallID == cvr.MallID, update: update);
                //新增日志
                await olra.Add(new OperatingLog() { ContentAfter = newRule, ContentBefore = contentAfter, MallID = cvr.MallID, GroupID = cvr.GroupID, OperatingID = cvr.CreateID, OperatingName = cvr.CreateName, OperatingTime = cvr.UpdateTime, TableName = TableName, Type = Enum.LogType.Update });

                return newRule;
            }
            return null;
        }

        #endregion

        #region 变更券模板激活状态
        /// <summary>
        /// 变更券模板激活状态
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="activeStatus">激活状态</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        /// <returns></returns>
        [Mallcoo.BzLog.AOP.BzLogAdviceAsync(BzType = Entity.Util.BZ_LOG_TYPE, ConnName = CONNECTION_NAME, DBName = DB_NAME, EntityName = Entity.Util.ENTITY_NAMESPACE_DOT + nameof(CardVoucherRule))]
        public async Task ChangeActive(long id, long mallID, ActiveStatus activeStatus, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);
            var update = Update.Set(x => x.ActiveStatus, activeStatus)
                .Set(x => x.UpdateID, updateID)
                .Set(x => x.UpdateName, updateName)
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion

        #region 修改库存

        /// <summary>
        /// 修改库存
        /// </summary>
        /// <param name="id">卡券模板ID</param>
        /// <param name="storeCount">库存(正数加，负数减)</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <returns></returns>
        [Mallcoo.BzLog.AOP.BzLogAdviceAsync(BzType = Entity.Util.BZ_LOG_TYPE, ConnName = CONNECTION_NAME, DBName = DB_NAME, EntityName = Entity.Util.ENTITY_NAMESPACE_DOT + nameof(CardVoucherRule))]
        public async Task<CardVoucherRule> OperatingStoreCount(long id, int storeCount, long mallID, long groupID
            , long userID, string userName)
        {
            CardVoucherRule cvr;
            string msg = "";
            try
            {
                var update = Update.Inc(nameof(CardVoucherRule.StoreCount), storeCount).Inc(nameof(CardVoucherRule.StoreOverCount), storeCount)
                    .Set(x => x.UpdateID, userID).Set(x => x.UpdateName, userName).Set(x => x.UpdateTime, DateTime.Now);
                var filter = Filter.And(Filter.Eq(nameof(Entity.Util._id), id));
                if (storeCount < 0)
                {
                    filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.StoreCount), Math.Abs(storeCount)), Filter.Gte(nameof(CardVoucherRule.StoreOverCount), Math.Abs(storeCount)));
                }
                cvr = await this.FindOneAndUpdateAsync(filter, update);
            }
            catch (Exception)
            {
                msg = "更新失败";
                return null;
            }
            finally
            {
                //新增日志
                await olra.Add(new OperatingLog()
                {
                    ContentAfter = "对ID为【" + id + "】的数据更新库存【" + storeCount + "】【更新总库存及剩余库存】",
                    ContentBefore = msg,
                    MallID = mallID,
                    GroupID = groupID,
                    OperatingID = userID,
                    OperatingName = userName,
                    OperatingTime = DateTime.Now,
                    TableName = TableName,
                    Type = Enum.LogType.UpdateStoreCount
                });
            }
            return cvr;
        }

        #endregion

        #region 修改可用库存

        /// <summary>
        /// 修改可用库存
        /// </summary>
        /// <param name="id">卡券模板ID</param>
        /// <param name="storeOverCount">库存(正数加，负数减)</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <returns></returns>
        [Mallcoo.BzLog.AOP.BzLogAdviceAsync(BzType = Entity.Util.BZ_LOG_TYPE, ConnName = CONNECTION_NAME, DBName = DB_NAME, EntityName = Entity.Util.ENTITY_NAMESPACE_DOT + nameof(CardVoucherRule))]
        public async Task<CardVoucherRule> OperatingStoreOverGount(long id, int storeOverCount, long mallID, long groupID, long userID, string userName)
        {
            CardVoucherRule cvr;
            string msg = "";
            try
            {
                var update = Update.Inc(nameof(CardVoucherRule.StoreOverCount), storeOverCount).Set(x => x.UpdateTime, DateTime.Now);
                var filter = Filter.And(Filter.Eq(nameof(Entity.Util._id), id));
                if (storeOverCount < 0)
                {
                    filter = Filter.And(filter,
                        Filter.Gte(nameof(CardVoucherRule.StoreOverCount), Math.Abs(storeOverCount)));
                }
                cvr = await this.FindOneAndUpdateAsync(filter, update);
            }
            catch (Exception)
            {
                msg = "更新失败";
                return null;
            }
            finally
            {
                //新增日志
                await olra.Add(new OperatingLog() { ContentAfter = "对ID为【" + id + "】的数据更新库存【" + storeOverCount + "】【仅更新剩余库存】", ContentBefore = msg, GroupID = groupID, MallID = mallID, OperatingID = userID, OperatingName = userName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.UpdateStoreCount });
            }

            return cvr;
        }

        #endregion


        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(CardVoucherRule cvr)
        {
            await this.InsertAsync(cvr, writeConcern: WriteConcern.Acknowledged);
            //新增日志
            await olra.Add(new OperatingLog() { ContentAfter = cvr, MallID = cvr.MallID, OperatingID = cvr.CreateID, OperatingName = cvr.CreateName, OperatingTime = cvr.CreateTime, TableName = TableName, Type = Enum.LogType.Add });
        }

        #endregion

        #region 获取查询条件
        /// <summary>
        /// 获取查询条件【应该废弃了吧】
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherRule> GetSelectWhere2(CardVoucherRule cvr, List<CardVoucherType> typeList, DateTime createTimeBegin, DateTime createTimeEnd, CheckState[] checkStatList = null, long? shopID = 0, bool isStock = false)
        {
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherRule.MallID), cvr.MallID));

            if (cvr.State > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.State), cvr.State));
            }

            if (!string.IsNullOrEmpty(cvr.ConsumerHotline))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.ConsumerHotline), cvr.ConsumerHotline));
            }

            if (cvr.CreateID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.CreateID), cvr.CreateID));
            }

            if (!string.IsNullOrEmpty(cvr.CreateName))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.CreateName), cvr.CreateName));
            }

            if (createTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(CardVoucherRule.CreateTime), createTimeBegin));
            }

            if (createTimeEnd > DateTime.MinValue && createTimeEnd > createTimeBegin)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.CreateTime), createTimeEnd));
            }

            if (!string.IsNullOrEmpty(cvr.Name))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.Name), cvr.Name));
            }

            if (!string.IsNullOrEmpty(cvr.RuleNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.RuleNo), cvr.RuleNo));
            }

            if (cvr.Type > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.Type), cvr.Type));
            }
            else
            {
                if (typeList != null && typeList.Count > 0)
                {
                    filter = Filter.And(filter, Filter.Where(x => typeList.Contains(x.Type)));
                }
            }

            if (cvr.Verification != VerificationType.None)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.Verification), cvr.Verification));
            }

            if (cvr.IndateType == IndateType.Fixed && cvr.FixedDateEnd > DateTime.MinValue)
            {
                filter = Filter.Or(
                 Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.FixedDateEnd), cvr.FixedDateEnd)),
                 Filter.And(filter, Filter.Lt(nameof(CardVoucherRule.FixedDateEnd), Convert.ToDateTime("1970/01/01 8:0:0")))
             );
            }

            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.WXCheckState), CheckState.Success));

            if (checkStatList != null && checkStatList.Length > 0)
            {
                filter = filter & Filter.Where(x => checkStatList.Contains(x.WXCheckState));
            }

            if (shopID.HasValue && shopID.Value > 0)
            {
                filter = filter & Filter.Eq((nameof(CardVoucherRule.JoinShopList) + ".ID"), shopID.Value);
            }

            if (isStock)
            {
                filter = filter & Filter.Where(x => x.StoreCount > 0 && x.StoreOverCount > 0);
            }

            /**
             * 券模板中满足条件的有效期如下：
             * 1. 没有有效期
             * 2. 固定日期，且结束时间不能小于当前时间
             */
            List<IndateType> ok_IndateTypeList = new List<IndateType>() { IndateType.Empty, IndateType.RelativeDays, IndateType.RelativeCycle };
            filter = filter & Filter.Where(x => ok_IndateTypeList.Contains(x.IndateType) || (x.IndateType == IndateType.Fixed && x.FixedDateEnd > DateTime.Now));

            return filter;
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherRule> GetSelectWhere3(CardVoucherRule cvr, DateTime createTimeBegin
            , DateTime createTimeEnd, CheckState[] checkStatList = null, long? joinShopID = 0, bool isStock = false
            , bool isPWDVer = false, bool isThirdVCode = false, ContractModel.BlevelType blevelType = ContractModel.BlevelType.None
            , DateTime updateTimeBegin = default(DateTime), DateTime updateTimeEnd = default(DateTime))
        {
            FilterDefinition<CardVoucherRule> filter = null;
            //商家券模板 或 商场券模板 或 集团券模板
            if (cvr.MallID > 0)
            {
                filter = Filter.Where(x => x.MallID == cvr.MallID);
            }
            else
            {
                filter = Filter.Where(x => x.GroupID == cvr.GroupID);
            }
            if (cvr.ShopID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopID == cvr.ShopID));
            }

            #region 券模板所属方
            switch (blevelType)
            {
                case ContractModel.BlevelType.Group:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.OneSelf));
                    break;
                case ContractModel.BlevelType.Mall:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Mall && x.CreateLevelType == CreateLevelType.OneSelf));
                    break;
                case ContractModel.BlevelType.GroupToMall:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution));
                    break;
                case ContractModel.BlevelType.Shop:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.OneSelf));
                    break;
                case ContractModel.BlevelType.Shop_And_ShopToMall:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Shop));
                    break;
            }
            #endregion

            if (cvr.State > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.State), cvr.State));
            }

            if (!string.IsNullOrEmpty(cvr.ConsumerHotline))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.ConsumerHotline), cvr.ConsumerHotline));
            }

            if (cvr.CreateID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.CreateID), cvr.CreateID));
            }

            if (!string.IsNullOrEmpty(cvr.CreateName))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.CreateName), cvr.CreateName));
            }

            if (createTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.CreateTime), createTimeBegin));
            }

            if (createTimeEnd > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(CardVoucherRule.CreateTime), createTimeEnd));
            }

            if (updateTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.UpdateTime), updateTimeBegin));
            }

            if (updateTimeEnd > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(CardVoucherRule.UpdateTime), updateTimeEnd));
            }

            //默认-1为不参与查询
            if (cvr.ID > 0)//id参与查询
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.ID), cvr.ID));
            }
            else
            {
                if (!string.IsNullOrEmpty(cvr.Name))
                {
                    Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(cvr.Name), RegexOptions.IgnoreCase);
                    filter = Filter.And(filter, Filter.Regex(nameof(CardVoucherRule.Name), new BsonRegularExpression(regexString)));
                }

                if (!string.IsNullOrEmpty(cvr.RuleNo))
                {
                    Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(cvr.RuleNo), RegexOptions.IgnoreCase);
                    filter = Filter.And(filter, Filter.Regex(nameof(CardVoucherRule.RuleNo), new BsonRegularExpression(regexString)));
                }

            }
            if (cvr.GroupRuleID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.GroupRuleID), cvr.GroupRuleID));
            }
            if (!string.IsNullOrWhiteSpace(cvr.GroupRuleNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.GroupRuleNo), cvr.GroupRuleNo));
            }

            if (cvr.Type > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.Type), cvr.Type));
            }

            if (cvr.Verification != VerificationType.None)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.Verification), cvr.Verification));
            }

            if (cvr.WXCheckState != CheckState.None)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.WXCheckState), cvr.WXCheckState));
            }

            if (cvr.FixedDateEnd != DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.FixedDateEnd), cvr.FixedDateEnd));
            }



            if (checkStatList != null && checkStatList.Length > 0)
            {
                filter = filter & Filter.Where(x => checkStatList.Contains(x.WXCheckState));
            }

            if (joinShopID.HasValue && joinShopID.Value > 0)
            {
                filter = filter & Filter.Eq((nameof(CardVoucherRule.JoinShopList) + ".ID"), joinShopID.Value);
            }

            if (isStock)
            {
                filter = filter & Filter.Where(x => x.StoreCount > 0 && x.StoreOverCount > 0);
            }

            if (isPWDVer)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.IsPwdForVerify), cvr.IsPwdForVerify));
            }

            if (isThirdVCode)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.IsThirdVCode), cvr.IsThirdVCode));
            }

            if (cvr.ActiveStatus != ActiveStatus.None)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.ActiveStatus), cvr.ActiveStatus));
            }

            return filter;
        }
        #endregion

        /// <summary>
        /// 变更核销规则版本
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <param name="verifiRuleVersionID">核销规则ID</param>
        /// <returns></returns>
        public async Task UpdateVerifyVersionID(long id, long verifiRuleVersionID)
        {
            var update = Update.Set(x => x.VerifiRuleVersionID, verifiRuleVersionID).Set(x => x.UpdateTime, DateTime.Now);
            await UpdateOneAsync(x => x.ID == id, update);
        }

        #region 通过商场ID+商户ID集合查询券模板【接口】

        /// <summary>
        /// 通过商场ID+商户ID集合查询券模板
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIDList"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetCVRByMallIDAndShopIDList(long mallID, List<long> shopIDList)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(CardVoucherRule.MallID), mallID),
                Filter.Eq(nameof(CardVoucherRule.State), 3),
                Filter.Eq(nameof(CardVoucherRule.Verification), 3),
                Filter.Or(
                    Filter.And(
                        Filter.Eq(nameof(CardVoucherRule.IsFixedDate), true),
                        Filter.Lte(nameof(CardVoucherRule.FixedDateBegin), DateTime.Now),
                        Filter.Gte(nameof(CardVoucherRule.FixedDateEnd), DateTime.Now)
                        ),
                    Filter.Eq(nameof(CardVoucherRule.IsFixedDate), false)
                )

            );
            if (shopIDList != null)
            {
                filter = Filter.And(filter, Filter.ElemMatch(nameof(CardVoucherRule.JoinShopList), (new FilterDefinitionBuilder<JoinShop>()).In("ID", shopIDList)));
            }

            var projection = Projection.Include(nameof(CardVoucherRule.ID)).Include(nameof(CardVoucherRule.Name)).Include(nameof(CardVoucherRule.JoinShopList));

            return await this.GetListAsync(filter, limit: 10000, sort: Sort.Descending(nameof(CardVoucherRule.ID)), projection: projection);
        }

        #endregion

        #region 获取指定集团券ID下分配出去的所有券模板
        /// <summary>
        /// 获取指定集团券ID下分配出去的所有券模板【编辑券模板信息用】
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="groupRuleID">集团券模板ID</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetAllDistribByGroupRuleID(long groupID, long groupRuleID)
        {
            return await GetListAsync(GetAllDistribByGroupRuleIDFilter(groupID, groupRuleID));
        }

        /// <summary>
        /// 获取指定集团券ID下分配出去的所有券模板的ID
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="groupRuleID">集团券模板ID</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetAllDistribIDByGroupRuleID(long groupID, long groupRuleID)
        {
            var filter = GetAllDistribByGroupRuleIDFilter(groupID, groupRuleID);
            var projection = Projection.Include(x => x.ID);
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取指定集团券ID下分配出去的所有券模板 查询条件
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="groupRuleID"></param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherRule> GetAllDistribByGroupRuleIDFilter(long groupID, long groupRuleID)
        {
            var filter = Filter.Where(x => x.GroupID == groupID && x.MallID > 0 && x.GroupRuleID == groupRuleID
            && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution);

            return filter;
        }
        #endregion

        #region 集团券模板分配管理列表分页
        /// <summary>
        /// 集团券模板分配管理列表分页
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetBelongListPage(RuleBelongListView param)
        {
            var filter = GetBelongListPageSearchWhere(param);
            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo).Include(x => x.Name)
                .Include(x => x.IsEmptyValidityDate).Include(x => x.IsFixedDate).Include(x => x.IndateType)
                .Include(x => x.FixedDateBegin).Include(x => x.FixedDateEnd).Include(x => x.DelayEffectiveDays)
                .Include(x => x.DelayEffectiveTime).Include(x => x.EffectiveDays).Include(x => x.EffectiveTime)
                .Include(x => x.DateCycleType).Include(x => x.StoreCount).Include(x => x.StoreOverCount)
                .Include(x => x.MallID).Include(x => x.MallName)
                .Include(x => x.UpdateID).Include(x => x.UpdateName).Include(x => x.UpdateTime)
                .Include(x => x.GroupID).Include(x => x.GroupRuleID).Include(x => x.GroupRuleNo);
            var sort = Sort.Descending(x => x.UpdateTime);
            var skipCount = (param.PageIndex - 1) * param.PageSize;

            return await GetListAsync(filter: filter, sort: sort, limit: param.PageSize, skip: skipCount);
        }

        /// <summary>
        /// 集团券模板分配管理列表总数量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<long> GetBelongListCount(RuleBelongListView param)
        {
            var filter = GetBelongListPageSearchWhere(param);

            return await CountAsync(filter);
        }

        /// <summary>
        /// 集团券模板分配管理列表分页 查询条件拼接
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherRule> GetBelongListPageSearchWhere(RuleBelongListView param)
        {
            var filter = Filter.Where(x => x.GroupID == param.GroupID && x.LevelType == LevelType.Group
            && x.CreateLevelType == CreateLevelType.Distribution);

            #region 券模板主键ID
            if (param.RuleID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ID == param.RuleID));
            }
            #endregion

            #region 集团券模板ID
            if (param.GroupRuleID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupRuleID == param.GroupRuleID));
            }
            #endregion

            #region 接受分配商场ID
            if (param.DistributeMallIDList != null && param.DistributeMallIDList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => param.DistributeMallIDList.Contains(x.MallID)));
            }
            #endregion

            return filter;
        }
        #endregion

        #region 批量获取指定券模板的库存信息
        /// <summary>
        /// 批量获取指定券模板的库存信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetStoreListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.StoreCount).Include(x => x.StoreOverCount)
                .Include(x => x.State);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 获取指定集团券ID下分配出去的所有券模板【编辑券模板信息用】
        /// <summary>
        /// 获取指定集团券ID下分配出去的所有券模板【编辑券模板信息用】
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="groupRuleID">集团券模板ID</param>
        /// <param name="mallIDs">商场ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetDistribStoreByMalls(long groupID, long groupRuleID, IEnumerable<long> mallIDs)
        {
            var filter = Filter.Where(x => x.GroupID == groupID && mallIDs.Contains(x.MallID) && x.GroupRuleID == groupRuleID
            && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID)
                .Include(x => x.StoreCount).Include(x => x.StoreOverCount);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 修改当前券模板的集团券模板ID相关
        /// <summary>
        /// 修改当前券模板的集团券模板ID相关
        /// </summary>
        /// <param name="cvr">券模板实体</param>
        /// <returns></returns>
        public async Task UpdateGroupRuleIDByAdd(CardVoucherRule cvr)
        {
            var filter = Filter.Where(x => x.ID == cvr.ID);
            var update = Update.Set(x => x.GroupRuleID, cvr.ID).Set(x => x.GroupRuleNo, cvr.RuleNo).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion

        #region 获取商场是否有分配过集团券
        /// <summary>
        /// 获取商场是否有分配过集团券
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns>true：分配过，false：未分配</returns>
        public async Task<bool> IsDistribByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution);
            var projection = Projection.Include(x => x.ID);

            CardVoucherRule rule = await GetAsync(filter, projection);

            return rule != null;
        }
        #endregion

        #region 获取一批指定ID的集团券模板对应分配出去的券信息
        /// <summary>
        /// 获取一批指定ID的集团券模板对应分配出去的券信息
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="groupRuleIDs">对应集团券模板ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetDistribByIDs(long groupID, IEnumerable<long> groupRuleIDs)
        {
            var filter = Filter.Where(x => x.GroupID == groupID && groupRuleIDs.Contains(x.GroupRuleID)
            && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution);
            var projection = Projection.Include(x => x.ID).Include(x => x.GroupRuleID);

            return await GetListAsync(filter: filter, projection: projection, limit: 3000);
        }
        #endregion

        #region 根据券模板ID获取其对应的库存信息
        /// <summary>
        /// 根据券模板ID获取其对应的库存信息
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task<CardVoucherRule> GetStoreByID(long groupID, long mallID, long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            if (mallID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID == groupID));
            }
            var projection = Projection
                .Include(nameof(CardVoucherRule.State))
                .Include(nameof(CardVoucherRule.StoreCount))
                .Include(nameof(CardVoucherRule.StoreOverCount))
                .Include(nameof(CardVoucherRule.IsThirdVCode));
            return await GetAsync(filter, projection);
        }
        #endregion

        #region 删除指定券模板

        public async Task DeleteByID(long groupID, long mallID, long id, int storeCount, int storeOverCount, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && x.StoreCount == storeCount && x.StoreOverCount == storeOverCount);
            if (mallID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID == groupID));
            }
            var update = Update
                    .Set(nameof(CardVoucherRule.State), State.Deleted)
                    .Set(nameof(CardVoucherRule.UpdateID), updateID)
                    .Set(nameof(CardVoucherRule.UpdateName), updateName)
                    .Set(nameof(CardVoucherRule.UpdateTime), DateTime.Now);
            await FindOneAndUpdateAsync(filter, update);
        }
        #endregion



        #region 商户赠与商场的券模板列表分页
        /// <summary>
        /// 商户赠与商场的券模板列表分页
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetBestowalPage(BestowalRulePageRequest request)
        {
            var filter = GetBestowalPageSearchWhere(request);
            var sort = Sort.Descending(x => x.UpdateTime);
            var skipCount = (request.PageIndex - 1) * request.PageSize;

            return await GetListAsync(filter: filter, sort: sort, limit: request.PageSize, skip: skipCount);
        }

        /// <summary>
        /// 商户赠与商场的券模板列表总数量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<long> GetBestowalCount(BestowalRulePageRequest request)
        {
            var filter = GetBestowalPageSearchWhere(request);

            return await CountAsync(filter);
        }

        /// <summary>
        /// 商户赠与商场的券模板列表分页 查询条件拼接
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherRule> GetBestowalPageSearchWhere(BestowalRulePageRequest request)
        {
            var filter = Filter.Where(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.LevelType == LevelType.Shop
            && x.CreateLevelType == CreateLevelType.Distribution);

            #region 券模板名称
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                filter &= Filter.Where(x => x.Name.Contains(request.Name));
            }
            #endregion

            #region 券类别
            if (request.Type != CardVoucherType.None)
            {
                filter &= Filter.Where(x => x.Type == request.Type);
            }
            #endregion

            #region 有剩余库存
            if (request.IsStock)
            {
                filter &= Filter.Where(x => x.StoreOverCount > 0);
            }
            #endregion

            return filter;
        }
        #endregion

        #region 获取当前商户券模板分配出去的券模板
        /// <summary>
        /// 获取当前商户券模板分配出去的券模板集合
        /// </summary>
        /// <param name="shopRuleIDs">商户券模板ID集合</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetBestowalByShopRuleIDs(IEnumerable<long> shopRuleIDs, long mallID, long shopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID && shopRuleIDs.Contains(x.ShopRuleID)
            && x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.Distribution);

            return await GetListAsync(filter);
        }
        #endregion

        #region 将指定券模板变为草稿状态
        /// <summary>
        /// 将指定券模板变为草稿状态
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleID">券模板ID</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人</param>
        /// <returns></returns>
        public async Task UpdateToDraft(long mallID, long ruleID, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == ruleID && x.MallID == mallID);
            var update = Update.Set(x => x.ActiveStatus, ActiveStatus.Draft)
                .Set(x => x.UpdateID, updateID)
                .Set(x => x.UpdateName, updateName)
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion


        #region【刷数据使用】
        /// <summary>
        /// 分批获取券模板数据【刷数据使用】
        /// </summary>
        /// <param name="minID">最小ID</param>
        /// <param name="maxID">最大ID</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetListByFlushActive(long minID, long maxID)
        {
            var filter = Filter.Where(x => x.ID > minID && x.ID <= maxID);
            var projection = Projection.Include(x => x.ID).Include(x => x.ActiveStatus);

            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 激活一批指定的券模板
        /// </summary>
        /// <param name="ids">券模板ID集合</param>
        /// <returns></returns>
        public async Task UpdateBatchActive(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.ActiveStatus, ActiveStatus.Activated);

            await UpdateManyAsync(filter, update);
        }
        #endregion
    }
}
