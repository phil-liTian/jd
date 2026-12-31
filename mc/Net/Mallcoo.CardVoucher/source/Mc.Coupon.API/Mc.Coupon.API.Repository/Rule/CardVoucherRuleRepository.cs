using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.Repository.Mongo;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.Rule;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券模板信息-异步仓储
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

        //#region 查询模板ID列表中，过滤掉当前时间不能使用的模板

        ///// <summary>
        ///// 查询模板ID列表中，过滤掉当前时间不能使用的模板
        ///// </summary>
        ///// <param name="ruleids"></param>
        ///// <returns></returns>
        //public async Task<List<CardVoucherRule>> GetCurrentUsableRule(List<long> ruleids)
        //{
        //    List<long> result = new List<long>();

        //    var filter = Filter.In(nameof(CardVoucherRule.ID), ruleids);
        //    return await this.GetListAsync(filter);
        //}

        //#endregion

        #region 修改可用库存

        /// <summary>
        /// 修改可用库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storeOverCount"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<CardVoucherRule> OperatingStoreOverGount(long id, int storeOverCount, long mallID, long userID, string userName)
        {
            CardVoucherRule cvr;
            string msg = "";
            try
            {
                var update = Update.Inc(nameof(CardVoucherRule.StoreOverCount), storeOverCount);
                var filter = Filter.And(Filter.Eq(nameof(Mc.CardVoucher.Entity.Util._id), id));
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
                await olra.Add(new OperatingLog()
                {
                    ContentAfter = "对ID为【" + id + "】的数据更新剩余库存【" + storeOverCount + "】",
                    ContentBefore = msg,
                    MallID = mallID,
                    OperatingID = userID,
                    OperatingName = userName,
                    OperatingTime = DateTime.Now,
                    TableName = nameof(CardVoucherRule),
                    Type = LogType.UpdateStoreCount
                });
            }
            return cvr;
        }

        #endregion

        #region 获取卡券模板信息

        /// <summary>
        /// 获取卡券模板信息
        /// </summary>
        /// <param name="cvrID">卡券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByCVRIDAndMallID(long cvrID, long mallID)
        {
            return this.GetAsync(p => p.ID == cvrID && p.MallID == mallID);
        }


        /// <summary>
        /// 获取卡券模板信息
        /// </summary>
        /// <param name="cvrID">卡券模板NO</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<CardVoucherRule> GetByRuleNoAndMallID(string ruleNO, long mallID)
        {
            return this.GetAsync(p => p.RuleNo == ruleNO && p.MallID == mallID);
        }
        #endregion

        //#region 获取券模板【返回部分参数】

        ///// <summary>
        ///// 获取券模板【返回部分参数】
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public Task<List<CardVoucherRule>> GetByMallIDAndShopID(CardVoucherType type, long shopID, long mallID)
        //{
        //    var filter = Filter.And(
        //        Filter.Eq(nameof(CardVoucherRule.MallID), mallID));

        //    if (shopID > 0)
        //    {
        //        filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.JoinShopList) + "." + nameof(JoinShop.ID), shopID));
        //    }

        //    if (type != CardVoucherType.None)
        //    {
        //        filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.Type), type));
        //    }

        //    var projection = Projection
        //        .Include(nameof(CardVoucherRule.ID))
        //        .Include(nameof(CardVoucherRule.Name))
        //        .Include(nameof(CardVoucherRule.RuleNo))
        //        .Include(nameof(CardVoucherRule.Subtitle))
        //        .Include(nameof(CardVoucherRule.PartTimeList))
        //        .Include(nameof(CardVoucherRule.DPTList))
        //        .Include(nameof(CardVoucherRule.Type))
        //        .Include(nameof(CardVoucherRule.Deductible))
        //        .Include(nameof(CardVoucherRule.DiscountAmount))
        //        .Include(nameof(CardVoucherRule.InsteadMoney))
        //        .Include(nameof(CardVoucherRule.InsteadTime))
        //        .Include(nameof(CardVoucherRule.PartTimeList))
        //        .Include(nameof(CardVoucherRule.YouHuiInfo))
        //        .Include(nameof(CardVoucherRule.ReduceMoney))
        //        .Include(nameof(CardVoucherRule.ExchangeInfo))
        //        .Include(nameof(CardVoucherRule.ShowType))
        //        .Include(nameof(CardVoucherRule.Desc));

        //    return this.GetListAsync(filter, projection);
        //}

        //#endregion

        //#region 获取券模板【返回部分参数】

        ///// <summary>
        ///// 获取券模板【返回部分参数】
        ///// </summary>
        ///// <param name="cvrID">券模板ID[必填]</param>
        ///// <param name="shopID">商户ID[选填]</param>
        ///// <returns></returns>
        //public Task<CardVoucherRule> Get(long cvrID, long shopID)
        //{
        //    var filter = Filter.Eq(nameof(CardVoucherRule.ID), cvrID);
        //    if (shopID > 0)
        //    {
        //        filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.JoinShopList) + "." + nameof(JoinShop.ID), shopID));
        //    }

        //    var projection = Projection
        //        .Include(nameof(CardVoucherRule.ID))
        //        .Include(nameof(CardVoucherRule.RuleNo))
        //        .Include(nameof(CardVoucherRule.Name))
        //        .Include(nameof(CardVoucherRule.Subtitle))
        //        .Include(nameof(CardVoucherRule.PartTimeList))
        //        .Include(nameof(CardVoucherRule.DPTList))
        //        .Include(nameof(CardVoucherRule.Type))
        //        .Include(nameof(CardVoucherRule.Deductible))
        //        .Include(nameof(CardVoucherRule.ExchangeInfo))
        //        .Include(nameof(CardVoucherRule.DiscountAmount))
        //        .Include(nameof(CardVoucherRule.InsteadMoney))
        //        .Include(nameof(CardVoucherRule.InsteadTime))
        //        .Include(nameof(CardVoucherRule.PartTimeList))
        //        .Include(nameof(CardVoucherRule.YouHuiInfo))
        //        .Include(nameof(CardVoucherRule.ReduceMoney))
        //        .Include(nameof(CardVoucherRule.IsAllApplyBusiness))
        //        .Include(nameof(CardVoucherRule.ApplyChannelList))
        //        .Include(nameof(CardVoucherRule.Desc));

        //    return this.GetAsync(filter, projection);
        //}

        //#endregion

        //#region 通过模板ID查询规则信息[接口专用]

        ///// <summary>
        ///// 通过模板ID查询规则信息[接口专用]
        ///// </summary>
        ///// <param name="idList">模板ID集合</param>
        ///// <returns></returns>
        //public async Task<List<CardVoucherRule>> GetList(List<long> idList)
        //{
        //    var filter = Filter.Where(x => idList.Contains(x.ID));
        //    var projection = Projection.Exclude(x => x.GraphicDescList).Exclude(x => x.BusineServiceList).Exclude(x => x.EntranceList).Exclude(x => x.Desc);
        //    return await this.GetListAsync(filter: filter, projection: projection);
        //}

        //#endregion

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

        #region 修改库存
        /// <summary>
        /// 修改库存
        /// </summary>
        /// <param name="cvrid">卡券模板ID</param>
        /// <param name="storeCount">库存(正数加，负数减)</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <returns></returns>
        public async Task<CardVoucherRule> OperatingStoreCount(long cvrid, int storeCount, long mallID, long userID, string userName)
        {
            CardVoucherRule cvr;
            string msg = "";
            try
            {
                var update = Update.Inc(nameof(CardVoucherRule.StoreCount), storeCount).Inc(nameof(CardVoucherRule.StoreOverCount), storeCount);
                var filter = Filter.And(Filter.Eq(nameof(Mc.CardVoucher.Entity.Util._id), cvrid));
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
                await olra.Add(new OperatingLog() { ContentAfter = "对ID为【" + cvrid + "】的数据更新库存【" + storeCount + "】", ContentBefore = msg, MallID = mallID, OperatingID = userID, OperatingName = userName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.UpdateStoreCount });
            }
            return cvr;
        }
        #endregion

        #region 根据后台条件获取卡券模板列表

        public async Task<Tuple<List<CardVoucherRule>, long>> GetRules(CardVoucherRule cvr, List<CardVoucherType> typeList
            , DateTime createTimeBegin, DateTime createTimeEnd, DateTime updateTimeBegin, DateTime updateTimeEnd, CheckState[] checkStatList
            , int pageSize = 10, int pageIndex = 1, long? shopID = 0, bool isOnlyValidData = false, BlevelType blevelType = BlevelType.Mall
            , List<int> applyChannelList = null)
        {
            //取得查询条件
            var filter = GetSelectWhere(cvr, typeList, createTimeBegin, createTimeEnd, updateTimeBegin, updateTimeEnd, checkStatList, shopID, isOnlyValidData, blevelType, applyChannelList);
            var projection = Projection.Exclude(x => x.Desc).Exclude(x => x.UseDesc).Exclude(x => x.PartTimeList).Exclude(x => x.DPTList);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, projection: projection, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);

            return new Tuple<List<CardVoucherRule>, long>(dataList, count);
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="blevelType">所属方类别（查询用）</param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherRule> GetSelectWhere(CardVoucherRule cvr, List<CardVoucherType> typeList
            , DateTime createTimeBegin, DateTime createTimeEnd, DateTime updateTimeBegin, DateTime updateTimeEnd, CheckState[] checkStatList = null, long? shopID = 0
            , bool isOnlyValidData = false, BlevelType blevelType = BlevelType.Mall, List<int> applyChannelList = null)
        {
            FilterDefinition<CardVoucherRule> filter = null;

            #region 根据商场ID或集团ID查询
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

            if (createTimeBegin != null && createTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.CreateTime), createTimeBegin));
            }

            if (createTimeEnd != null && createTimeEnd > DateTime.MinValue && createTimeEnd > createTimeBegin)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(CardVoucherRule.CreateTime), createTimeEnd));
            }

            if (updateTimeBegin != null && updateTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherRule.UpdateTime), updateTimeBegin));
            }

            if (updateTimeEnd != null && updateTimeEnd > DateTime.MinValue && updateTimeEnd > updateTimeBegin)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(CardVoucherRule.UpdateTime), updateTimeEnd));
            }

            if (!string.IsNullOrEmpty(cvr.Name))
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(cvr.Name), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(CardVoucherRule.Name), new BsonRegularExpression(regexString)));
            }

            #region 券模板编号查询条件
            //券模板本身编号
            if (!string.IsNullOrEmpty(cvr.RuleNo) && cvr.RuleNo != "-1")
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(cvr.RuleNo), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(CardVoucherRule.RuleNo), new BsonRegularExpression(regexString)));
            }
            //集团券模板编号
            if (!string.IsNullOrEmpty(cvr.GroupRuleNo) && cvr.GroupRuleNo != "-1")
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(cvr.GroupRuleNo), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(CardVoucherRule.GroupRuleNo), new BsonRegularExpression(regexString)));
            }
            //商户券模板编号
            if (!string.IsNullOrEmpty(cvr.ShopRuleNo) && cvr.ShopRuleNo != "-1")
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(cvr.ShopRuleNo), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(CardVoucherRule.ShopRuleNo), new BsonRegularExpression(regexString)));
            }
            #endregion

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

            if (isOnlyValidData)
            {
                filter = filter & Filter.Where(x => x.StoreCount > 0 && x.StoreOverCount > 0);
                filter = filter & Filter.Where(x => x.IndateType != IndateType.Fixed || (x.IndateType == IndateType.Fixed && x.FixedDateEnd > DateTime.Now) || x.IndateType == IndateType.Empty);
                filter = filter & Filter.Where(x => x.ActiveStatus == ActiveStatus.Activated);
            }

            #region 券模板层级查询
            List<BlevelType> blevelList = GroupBlevel(blevelType);
            if (blevelList.Count > 0)
            {
                List<FilterDefinition<CardVoucherRule>> blevelFilterList = GetBlevelListFilter(blevelList);
                if (blevelFilterList.Count > 0)
                {
                    filter = filter & Filter.Or(blevelFilterList);
                }
            }
            #endregion

            //适用业务
            if (applyChannelList != null && applyChannelList.Count > 0)
            {
                filter = filter & Filter.Or(Filter.Where(x => x.IsAllApplyBusiness), Filter.In(nameof(CardVoucherRule.ApplyChannelList), applyChannelList));
            }

            return filter;
        }

        #region 组合所属方
        /// <summary>
        /// 组合所属方
        /// </summary>
        /// <param name="blevel"></param>
        /// <returns></returns>
        private List<BlevelType> GroupBlevel(BlevelType blevel)
        {
            List<BlevelType> blevelList = new List<BlevelType>();
            switch (blevel)
            {
                case BlevelType.Group: //集团
                case BlevelType.Mall: //商场
                case BlevelType.GroupToMall: //集团分配至商场
                case BlevelType.Shop:   //商户
                case BlevelType.ShopToMall: //商户赠与商场
                    blevelList.Add(blevel);
                    break;
                case BlevelType.Mall_GroupToMall_ShopToMall: //商场 和 集团分配至商场 和 商户赠与商场
                    blevelList.Add(BlevelType.Mall);
                    blevelList.Add(BlevelType.GroupToMall);
                    blevelList.Add(BlevelType.ShopToMall);
                    break;
                case BlevelType.Shop_And_ShopToMall: //商户 和 商户赠与商场
                    blevelList.Add(BlevelType.Shop);
                    blevelList.Add(BlevelType.ShopToMall);
                    break;
            }

            return blevelList;
        }
        #endregion

        #region 获取所属方对应的查询条件组合
        /// <summary>
        /// 获取所属方对应的查询条件组合
        /// </summary>
        /// <param name="blevels"></param>
        /// <returns></returns>
        private List<FilterDefinition<CardVoucherRule>> GetBlevelListFilter(List<BlevelType> blevels)
        {
            List<FilterDefinition<CardVoucherRule>> filterList = new List<FilterDefinition<CardVoucherRule>>();
            if (blevels == null || blevels.Count == 0)
            {
                return filterList;
            }

            foreach (var blevel in blevels)
            {
                switch (blevel)
                {
                    case BlevelType.Group: //集团
                        filterList.Add(Filter.Where(x => x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.OneSelf));
                        break;
                    case BlevelType.Mall: //商场
                        filterList.Add(Filter.Where(x => x.LevelType == LevelType.Mall && x.CreateLevelType == CreateLevelType.OneSelf));
                        break;
                    case BlevelType.GroupToMall: //集团分配至商场
                        filterList.Add(Filter.Where(x => x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution));
                        break;
                    case BlevelType.Shop:   //商户
                        filterList.Add(Filter.Where(x => x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.OneSelf));
                        break;
                    case BlevelType.ShopToMall: //商户赠与商场
                        filterList.Add(Filter.Where(x => x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.Distribution));
                        break;
                }
            }
            return filterList;
        }
        #endregion


        #endregion

        #region 获取指定券模板信息列表【发券接口专用】
        /// <summary>
        /// 获取指定券模板信息列表【发券接口专用】
        /// </summary>
        /// <param name="ids">券模板ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetListForSend(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.State == State.Normal);
            return await GetListAsync(filter);
        }
        #endregion


        /// <summary>
        /// 获取指定集团券模板分配到商场的券模板基础信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> GetBaseBelongListForGroupRule(GetDistributionForGroupRuleRequest request)
        {
            var filter = Filter.Where(x => x.GroupRuleNo == request.GroupRuleNo && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution);
            if (request.MallID > 0)
            {
                filter &= Filter.Where(x => x.MallID == request.MallID);
            }

            var projection = Projection.Include(x => x.ID).Include(x => x.RuleNo).Include(x => x.MallID)
                .Include(x => x.StoreCount).Include(x => x.StoreOverCount);

            return await GetListAsync(filter, projection);
        }
    }
}
