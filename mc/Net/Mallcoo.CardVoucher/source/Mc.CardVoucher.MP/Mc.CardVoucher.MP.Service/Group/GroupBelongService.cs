using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.Util;
using MongoDB.Repository;

namespace Mc.CardVoucher.MP.Service.Group
{
    /// <summary>
    /// 集团分配管理Service
    /// </summary>
    public class GroupBelongService
    {
        #region GetInstance
        private static Lazy<GroupBelongService> _lazy = new Lazy<GroupBelongService>(() => { return new GroupBelongService(); });
        public static GroupBelongService GetInstance => _lazy.Value;
        private GroupBelongService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券规则表 - 异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync CVRRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 商场表 - 异步仓储
        /// </summary>
        private MallRepositoryAsync MallRepAsync => RepositoryContainer.Resolve<MallRepositoryAsync>();

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 券规则Service
        /// </summary>
        private readonly CardVoucherRuleService CVRService = new CardVoucherRuleService();
        #endregion

        #region 集团券模板分配管理列表分页
        /// <summary>
        /// 集团券模板分配管理列表分页
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Result<List<GetBelongListPageModel>>> GetBelongListPage(RuleBelongListView param)
        {
            Result<List<GetBelongListPageModel>> result = new Result<List<GetBelongListPageModel>>();
            if (param == null || param.GroupID <= 0)
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            List<CardVoucherRule> cvrList = await CVRRepAsync.GetBelongListPage(param);
            if (cvrList.Count == 0) { return result; }

            List<GetBelongListPageModel> gblPageList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucherRule>, List<GetBelongListPageModel>>(cvrList);

            #region 获取其对应的集团券模板的库存信息
            IEnumerable<long> groupRuleIDs = gblPageList.Select(x => x.GroupRuleID);
            List<CardVoucherRule> cvrStoreList = await CVRRepAsync.GetStoreListByIDs(groupRuleIDs);
            foreach (var gbl in gblPageList)
            {
                //有效期描述
                gbl.UseSpanDsc = Business.CouponBusiness.GetUseSpanDsc(gbl.IndateType, gbl.FixedDateBegin, gbl.FixedDateEnd
                    , gbl.DelayEffectiveDays, gbl.DelayEffectiveTime, gbl.EffectiveDays, gbl.EffectiveTime, gbl.DateCycleType);

                CardVoucherRule cvrStore = cvrStoreList.FirstOrDefault(x => x.ID == gbl.GroupRuleID);
                if (cvrStore == null) { continue; }

                gbl.GroupStoreCount = cvrStore.StoreCount;
                gbl.GroupStoreOverCount = cvrStore.StoreOverCount;
            }
            #endregion

            //获取总数量
            long count = await CVRRepAsync.GetBelongListCount(param);

            //拼接结果集
            result.Data = gblPageList;
            result.Count = count;
            return result;
        }
        #endregion

        #region 集团券分配至商场设置列表分页
        /// <summary>
        /// 集团券分配至商场设置列表分页
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Result<List<GetRuleDistribPageModel>>> GetRuleDistribPage(GetRuleDistribPageView param)
        {
            Result<List<GetRuleDistribPageModel>> result = new Result<List<GetRuleDistribPageModel>>();

            #region 基础参数校验
            if (param == null || param.GroupID <= 0 || param.GroupRuleID <= 0
                || param.ChosenMallIDList == null || param.ChosenMallIDList.Count == 0)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 分页获取集团下的商场列表
            List<Mc.Mall.Entity.Mall> mallList = await MallRepAsync.GetPageByGroupID(param.GroupID, param.ChosenMallIDList, param.PageSize, param.PageIndex);
            if (mallList == null || mallList.Count == 0)
            {
                return result;
            }
            #endregion

            #region 获取商场对应的该集团券的分配情况
            IEnumerable<long> mallIDs = mallList.Select(x => x.ID);
            List<CardVoucherRule> distribStoreList = await CVRRepAsync.GetDistribStoreByMalls(param.GroupID, param.GroupRuleID, mallIDs);
            #endregion

            #region 拼接结果集
            result.Count = await MallRepAsync.GetPageCountByGroupID(param.GroupID, param.ChosenMallIDList);
            result.Data = new List<GetRuleDistribPageModel>();
            foreach (var mall in mallList)
            {
                GetRuleDistribPageModel grdpModel = new GetRuleDistribPageModel()
                {
                    MallID = mall.ID,
                    MallName = mall.Name
                };
                result.Data.Add(grdpModel);
                var mallRule = distribStoreList.FirstOrDefault(x => x.MallID == mall.ID);
                if (mallRule != null)
                {
                    grdpModel.RuleID = mallRule.ID;
                    grdpModel.StoreCount = mallRule.StoreCount;
                    grdpModel.StoreOverCount = mallRule.StoreOverCount;
                }
            }
            #endregion

            return result;
        }
        #endregion

        #region 保存集团券分配设置
        /// <summary>
        /// 保存集团券分配设置
        /// </summary>
        /// <param name="request">接口入参DTO</param>
        /// <param name="currentUserID">当前操作用户ID</param>
        /// <param name="currentUserName">当前操作用户名</param>
        /// <returns></returns>
        public async Task<Result> RuleDistribSave(RuleDistribSaveView param, long currentUserID, string currentUserName)
        {
            Result result = new Result();

            #region 基础参数校验
            if (param == null || param.GroupID <= 0 || param.GroupRuleID <= 0)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 对集团下的所有商场并进行提交数据校验
            result = await CheckMallAddStore(param);
            if (result.Code != Code.Success) { return result; }
            #endregion

            #region 获取当前集团券模板数据并做校验
            var checkGroupRuleStoreRespponse = await CheckGroupRuleStore(param);
            if (checkGroupRuleStoreRespponse.Code != Code.Success)
            {
                result.Code = checkGroupRuleStoreRespponse.Code;
                result.Message = checkGroupRuleStoreRespponse.Message;
                return result;
            }
            var groupRuleStore = checkGroupRuleStoreRespponse.Data;
            #endregion

            //向集团下的商场分配券模板库存
            result = await AddDistrib(param, groupRuleStore, currentUserID, currentUserName);

            return result;
        }

        #region 向集团下的商场分配券模板库存
        /// <summary>
        /// 向集团下的商场分配券模板库存
        /// </summary>
        /// <param name="param">接口入参DTO</param>
        /// <param name="groupRuleStore">集团券模板实体</param>
        /// <param name="currentUserID">当前操作用户ID</param>
        /// <param name="currentUserName">当前操作用户名</param>
        /// <returns></returns>
        private async Task<Result> AddDistrib(RuleDistribSaveView param, CardVoucherRule groupRuleStore
            , long currentUserID, string currentUserName)
        {
            Result result = new Result();

            IEnumerable<long> mallIDs = param.MallStoreAddList.Select(x => x.MallID);
            List<CardVoucherRule> mallRuleList = await CVRRepAsync.GetDistribStoreByMalls(param.GroupID, param.GroupRuleID, mallIDs);

            //先扣除集团券中的库存
            int groupRuleStoreCount = param.MallStoreAddList.Sum(x => x.StoreCount);
            groupRuleStore = await CVRRepAsync.OperatingStoreOverGount(groupRuleStore.ID, -groupRuleStoreCount, groupRuleStore.MallID, groupRuleStore.GroupID, currentUserID, currentUserName);
            if (groupRuleStore == null)
            {
                result.Code = Code.StockNotEnough;
                result.Message = "券可用库存不足，无法进行分配操作";
                return result;
            }

            foreach (var mallAddStore in param.MallStoreAddList)
            {
                CardVoucherRule mallRule = mallRuleList.FirstOrDefault(x => x.MallID == mallAddStore.MallID);
                #region 商场中没有分配过时，向该商场新增一条券模板
                if (mallRule == null)
                {
                    mallRule = ModelConverter.ConvertObject<CardVoucherRule, CardVoucherRule>(groupRuleStore);
                    mallRule.GroupRuleID = groupRuleStore.ID;
                    mallRule.GroupRuleNo = groupRuleStore.RuleNo;
                    mallRule.MallID = mallAddStore.MallID;
                    mallRule.MallName = mallAddStore.MallName;
                    mallRule.MallLogo = mallAddStore.MallLogo;
                    mallRule.CreateLevelType = CreateLevelType.Distribution;
                    mallRule.StoreCount = mallRule.StoreOverCount = mallAddStore.StoreCount;
                    await CVRService.Add(mallRule, 3, currentUserID, currentUserName);
                }
                #endregion
                #region 商场中已经分配过时，变更其对应的总库存和剩余库存
                else
                {
                    await CVRRepAsync.OperatingStoreCount(mallRule.ID, mallAddStore.StoreCount, mallAddStore.MallID, param.GroupID, currentUserID, currentUserName);
                }
                #endregion
            }

            return result;
        }
        #endregion

        #region 对当前集团券模板数据做校验
        /// <summary>
        /// 对当前集团券模板数据做校验
        /// </summary>
        /// <param name="param">接口入参DTO</param>
        /// <returns></returns>
        private async Task<Result<CardVoucherRule>> CheckGroupRuleStore(RuleDistribSaveView param)
        {
            Result<CardVoucherRule> result = new Result<CardVoucherRule>();

            //获取对应券集团数据
            CardVoucherRule groupRuleStore = await CVRRepAsync.GetByCVRIDAndMallID(param.GroupRuleID, 0, param.GroupID);
            if (groupRuleStore == null)
            {
                result.Code = Code.DataError;
                result.Message = result.Code.Description();
                return result;
            }

            #region 对集团数据做基本校验
            if (groupRuleStore.State != State.Normal)
            {
                result.Code = Code.DataError;
                result.Message = "要分配的集团券模板状态异常，请确认后再分配";
                return result;
            }
            if (groupRuleStore.StoreOverCount <= 0)
            {
                result.Code = Code.StockNotEnough;
                result.Message = "要分配的集团券剩余可用库存为0，无法再新增分配";
                return result;
            }
            #endregion

            #region 对要分配到各商场的券模板做校验
            int sumMallAddStore = param.MallStoreAddList.Sum(x => x.StoreCount);
            if (groupRuleStore.StoreOverCount < sumMallAddStore)
            {
                result.Code = Code.StockNotEnough;
                result.Message = string.Format("要分配的集团券剩余可用库存为不足，无法分配（可用库存：{0}，合计新增库存：{1}）", groupRuleStore.StoreOverCount, sumMallAddStore);
                return result;
            }
            #endregion

            result.Data = groupRuleStore;
            return result;
        }
        #endregion

        #region 对新增库存分配的商场做校验
        /// <summary>
        /// 对新增库存分配的商场做校验
        /// </summary>
        /// <param name="param">接口入参DTO</param>
        /// <returns></returns>
        private async Task<Result> CheckMallAddStore(RuleDistribSaveView param)
        {
            Result result = new Result();

            #region 基础参数校验
            if (param.MallStoreAddList == null || param.MallStoreAddList.Count == 0)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            //获取集团下的所有商场
            var allMallList = await cmsService.GetMallBaseInfoList(param.GroupID, 0);

            StringBuilder sb_mallMsg = new StringBuilder();
            foreach (var storeMall in param.MallStoreAddList)
            {
                if (storeMall == null || storeMall.MallID <= 0)
                {
                    sb_mallMsg.AppendFormat("数据异常、");
                    continue;
                }

                var rawMall = allMallList.First(x => x.ID == storeMall.MallID);
                if (storeMall.StoreCount <= 0)
                {
                    sb_mallMsg.AppendFormat("“{0}”商场分配库存数必须大于0、", rawMall.Name);
                    continue;
                }

                storeMall.MallName = rawMall.Name;
                storeMall.MallLogo = rawMall.Logo;
            }

            string mallMsg = sb_mallMsg.ToString();
            if (!string.IsNullOrEmpty(mallMsg))
            {
                result.Code = Code.ParameterError;
                result.Message = mallMsg.TrimEnd('、');
                return result;
            }

            #region 重复数据校验
            if (param.MallStoreAddList.GroupBy(x => x.MallID).Where(g => g.Count() > 1).Count() > 0)
            {
                result.Code = Code.ParameterError;
                result.Message = "分配商场数据有重复的商场，请确认后重试";
                return result;
            }
            #endregion

            return result;
        }
        #endregion

        #endregion

        #region 集团分配至商场的可用库存更改
        /// <summary>
        /// 集团分配至商场的可用库存更改
        /// </summary>
        /// <param name="param">接口入参DTO</param>
        /// <param name="currentUserID">修改人ID</param>
        /// <param name="currentUserName">修改人名称</param>
        /// <returns></returns>
        public async Task<Result> OperatingBelongStore(OperatingBelongStoreView param
            , long currentUserID, string currentUserName)
        {
            Result result = new Result();

            #region 基础参数校验
            if (param == null || param.GroupID <= 0 || param.MallID <= 0 || param.GroupRuleID <= 0 || param.MallRuleID <= 0
                || param.StoreCount == 0)
            {
                result.Code = Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            //给分配至商场的券模板加库存
            if (param.StoreCount > 0)
            {
                result = await BelongStoreAdd(param, currentUserID, currentUserName);
            }
            //给分配至商场的券模板减库存
            else
            {
                result = await BelongStoreReduce(param, currentUserID, currentUserName);
            }

            if (string.IsNullOrEmpty(result.Message))
            {
                result.Message = result.Code.Description();
            }
            return result;
        }

        #region 给分配至商场的券模板加库存
        /// <summary>
        /// 给分配至商场的券模板加库存
        /// </summary>
        /// <param name="param">接口入参DTO</param>
        /// <param name="currentUserID">修改人ID</param>
        /// <param name="currentUserName">修改人名称</param>
        /// <returns></returns>
        private async Task<Result> BelongStoreAdd(OperatingBelongStoreView param
            , long currentUserID, string currentUserName)
        {
            Result result = new Result();

            #region 1. 先扣对应集团券模板的可用库存
            CardVoucherRule groupRule = await CVRRepAsync.OperatingStoreOverGount(param.GroupRuleID, -param.StoreCount, param.MallID, param.GroupID, currentUserID, currentUserName);
            if (groupRule == null)
            {
                result.Code = Code.DataError;
                result.Message = "库存更新失败[1]";
                return result;
            }
            #endregion

            #region 2. 再增加商场自己的券模板的总库存和可用库存
            CardVoucherRule mallRule = await CVRRepAsync.OperatingStoreCount(param.MallRuleID, param.StoreCount, param.MallID, param.GroupID, currentUserID, currentUserName);
            if (mallRule == null)
            {
                result.Code = Code.DataError;
                result.Message = "库存更新失败[2]";
                return result;
            }
            #endregion

            return result;
        }
        #endregion

        #region 给分配至商场的券模板减库存
        /// <summary>
        /// 给分配至商场的券模板减库存
        /// </summary>
        /// <param name="param">接口入参DTO</param>
        /// <param name="currentUserID">修改人ID</param>
        /// <param name="currentUserName">修改人名称</param>
        /// <returns></returns>
        private async Task<Result> BelongStoreReduce(OperatingBelongStoreView param
            , long currentUserID, string currentUserName)
        {
            Result result = new Result();

            #region 1. 先扣商场券模板的总库存和可用库存
            CardVoucherRule mallRule = await CVRRepAsync.OperatingStoreCount(param.MallRuleID, param.StoreCount, param.MallID, param.GroupID, currentUserID, currentUserName);
            if (mallRule == null)
            {
                result.Code = Code.DataError;
                result.Message = "库存更新失败[1]";
                return result;
            }
            #endregion

            #region 2. 再增加对应集团券模板的可用库存
            CardVoucherRule groupRule = await CVRRepAsync.OperatingStoreOverGount(param.GroupRuleID, -param.StoreCount, param.MallID, param.GroupID, currentUserID, currentUserName);
            if (groupRule == null)
            {
                result.Code = Code.DataError;
                result.Message = "库存更新失败[2]";
                return result;
            }
            #endregion

            return result;
        }
        #endregion

        #endregion
    }
}
