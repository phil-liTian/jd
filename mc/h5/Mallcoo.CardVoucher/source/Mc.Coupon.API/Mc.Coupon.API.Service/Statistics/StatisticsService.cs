using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Basic;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.Statistics;
using Mc.Coupon.API.Repository;
using Mc.Coupon.API.Repository.Statistics;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Entity;
using Mc.Coupon.API.Business;
using System.Diagnostics;

namespace Mc.Coupon.API.Service.Statistics
{
    /// <summary>
    /// 统计服务（新）
    /// </summary>
    public class StatisticsService
    {
        ///// <summary>
        ///// 从web.config中读取配置，在 es 和 mongodb 中自如切换
        ///// </summary>
        //private bool OpenEs => bool.Parse(System.Configuration.ConfigurationManager.AppSettings[nameof(OpenEs)]);

        #region GetInstance
        private static readonly Lazy<StatisticsService> _lazy = new Lazy<StatisticsService>(() => { return new StatisticsService(); });
        public static StatisticsService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private StatisticsService() { }
        #endregion

        #region 初始化

        ///// <summary>
        ///// 每日发券统计-异步仓储
        ///// </summary>
        //private DailySCStatisticsRepositoryAsync dscsRepAsync => RepositoryContainer.Resolve<DailySCStatisticsRepositoryAsync>();

        ///// <summary>
        ///// 累计发券统计-异步仓储
        ///// </summary>
        //private TotalSCStatisticsRepositoryAsync tscsRepAsync => RepositoryContainer.Resolve<TotalSCStatisticsRepositoryAsync>();

        /// <summary>
        /// 每日核销统计-异步仓储
        /// </summary>
        private DailyVerifyStatisticsV2RepositoryAsync dvsRepAsync => RepositoryContainer.Resolve<DailyVerifyStatisticsV2RepositoryAsync>();

        /// <summary>
        /// 累计核销统计-异步仓储
        /// </summary>
        private TotalVerifyStatisticsV2RepositoryAsync tvsRepAsync => RepositoryContainer.Resolve<TotalVerifyStatisticsV2RepositoryAsync>();

        ///// <summary>
        ///// 券模板表-异步仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync cvrRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        ///// <summary>
        ///// 券表-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        ///// <summary>
        ///// 券表 - es - 异步仓储
        ///// </summary>
        //private CardVoucherInfoRepository_ES cviRepAsync_ES => RepositoryContainer.Resolve<CardVoucherInfoRepository_ES>();

        ///// <summary>
        ///// 券生命周期表-异步仓储
        ///// </summary>
        //private CouponLifeCycleRepositoryAsync clcRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        ///// <summary>
        ///// 券生命周期表-ES-异步仓储
        ///// </summary>
        //private CouponLifeCycleRepositoryAsync_ES clcRepAsync_ES => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync_ES>();
        #endregion

        //#region 商场/商户 发券统计

        ///// <summary>
        ///// 商场/商户 发券统计
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="cvrID">券模板ID</param>
        ///// <param name="operaID">操作人ID</param>
        ///// <param name="operaName">操作人名称</param>
        ///// <param name="sendType">发券方</param>
        ///// <param name="statisticCount">统计数量（默认+1）</param>
        ///// <returns></returns>
        //public async Task SendStatistics(long mallID, long shopID, long cvrID, long operaID, string operaName, OperationMethod sendType, int statisticCount = 1)
        //{
        //    /*
        //     * 发券统计说明如下：
        //     * 统计类别 商场ID      商户ID      券模板ID      统计数量
        //     * 商场：1. MallID   +       0   +     CVRID   ->       +1
        //     *       2. MallID   +       0   +         0   ->       +1
        //     *       
        //     * 商户：1. MallID   +  ShopID   +     CVRID   ->       +1
        //     *       2. MallID   +  ShopID   +         0   ->       +1
        //     *       
        //     * 总和：1. MallID   +       0   +     CVRID   ->       +1
        //     *       2. MallID   +       0   +         0   ->       +1 
        //     * 注：
        //     * 1.若发券方是商场，则仅记录“商场”和“总和”
        //     * 2.若发券方是商户，则仅记录“商户”和“总和”
        //     * 3.“商场”和“商户”相互独立，“商户”发券时，不会在“商场”中操作统计数量
        //     */

        //    if (sendType == OperationMethod.None)
        //    {
        //        return;
        //    }

        //    long createTimeCount = Mc.Util.TimeHelper.GetDaysNumber();
        //    if (sendType == OperationMethod.Mall)    //商场统计
        //    {
        //        StatisticsType sType = StatisticsType.Mall;
        //        #region 每日发券统计
        //        //1. 商场每日发券
        //        await dscsRepAsync.Statistics(mallID, 0, 0, createTimeCount, operaID, operaName, sType, statisticCount);
        //        //2. 商场下的券模板每日发券
        //        await dscsRepAsync.Statistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
        //        #endregion
        //        #region 累计发券统计（维度与统计方法与每日发券统计完全一致）
        //        await tscsRepAsync.Statistics(mallID, 0, 0, operaID, operaName, sType, statisticCount);
        //        await tscsRepAsync.Statistics(mallID, 0, cvrID, operaID, operaName, sType, statisticCount);
        //        #endregion
        //    }
        //    else if (sendType == OperationMethod.Shop && shopID > 0) //商户统计
        //    {
        //        StatisticsType sType = StatisticsType.Shop;
        //        #region 每日发券统计
        //        //1. 商场下的商户每日发券
        //        await dscsRepAsync.Statistics(mallID, shopID, 0, createTimeCount, operaID, operaName, sType, statisticCount);
        //        //2. 商场下的商户下的券模板每日发券
        //        await dscsRepAsync.Statistics(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
        //        #endregion
        //        #region 累计发券统计（维度与统计方法与每日发券统计完全一致）
        //        await tscsRepAsync.Statistics(mallID, shopID, 0, operaID, operaName, sType, statisticCount);
        //        await tscsRepAsync.Statistics(mallID, shopID, cvrID, operaID, operaName, sType, statisticCount);
        //        #endregion
        //    }
        //    //总和统计（商场 + 商户）
        //    StatisticsType sumType = StatisticsType.MallShopSum;
        //    #region 每日发券统计
        //    await dscsRepAsync.Statistics(mallID, 0, 0, createTimeCount, operaID, operaName, sumType, statisticCount);
        //    await dscsRepAsync.Statistics(mallID, 0, cvrID, createTimeCount, operaID, operaName, sumType, statisticCount);
        //    #endregion
        //    #region 累计发券统计（维度与统计方法与每日发券统计完全一致）
        //    await tscsRepAsync.Statistics(mallID, 0, 0, operaID, operaName, sumType, statisticCount);
        //    await tscsRepAsync.Statistics(mallID, 0, cvrID, operaID, operaName, sumType, statisticCount);
        //    #endregion
        //}

        //#endregion

        #region 商场/商户 核销统计
        /// <summary>
        /// 商场/商户 核销统计
        /// </summary>
        /// <param name="mallID">核销商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="operaID">操作人ID</param>
        /// <param name="operaName">操作人名称</param>
        /// <param name="verifyType">核销方</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task VerifyStatistics_Count(long mallID, long shopID, long cvrID, long operaID, string operaName, OperationMethod verifyType, int statisticCount = 1)
        {
            await VerifyStatistics(mallID, shopID, cvrID, operaID, operaName, verifyType, 1, statisticCount);
        }
        #endregion

        #region 商场/商户 核销券的撤销核销统计
        /// <summary>
        /// 商场/商户 撤销核销统计（统计该商户核销的券中，有多少是被撤销的）
        /// 商场/商户 
        /// </summary>
        /// <param name="mallID">核销商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="operaID">操作人ID</param>
        /// <param name="operaName">操作人名称</param>
        /// <param name="cancelVerifyType">撤销核销方</param>
        /// <param name="verifyTime">核销时间（注意是核销时间）</param>
        /// <returns></returns>
        public async Task VerifyStatistics_CancelCount(long mallID, long shopID, long cvrID, long operaID, string operaName, OperationMethod cancelVerifyType, DateTime verifyTime)
        {
            await VerifyStatistics(mallID, shopID, cvrID, operaID, operaName, cancelVerifyType, 2, time: verifyTime);
        }

        /// <summary>
        /// 商场/商户 核销/撤销核销 统计
        /// </summary>
        /// <param name="mallID">核销/撤销核销 商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="operaID">操作人ID</param>
        /// <param name="operaName">操作人名称</param>
        /// <param name="verifyType">核销方</param>
        /// <param name="type">统计（1：核销统计，2：撤销核销）</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        private async Task VerifyStatistics(long mallID, long shopID, long cvrID, long operaID, string operaName, OperationMethod verifyType, int type = 1, int statisticCount = 1, DateTime? time = null)
        {
            /*
             * 核销统计说明如下：
             * 统计类别 商场ID      商户ID      券模板ID      统计数量
             * 商场：1. MallID   +       0   +     CVRID   ->       +1
             *       2. MallID   +       0   +         0   ->       +1
             *       
             * 商户：1. MallID   +  ShopID   +     CVRID   ->       +1
             *       2. MallID   +  ShopID   +         0   ->       +1
             *       
             * 总和：1. MallID   +       0   +     CVRID   ->       +1
             *       2. MallID   +       0   +         0   ->       +1 
             * 注：
             * 1.若核销方是商场，则仅记录“商场”和“总和”
             * 2.若核销方是商户，则仅记录“商户”和“总和”
             * 3.“商场”和“商户”相互独立，“商户”核销时，不会在“商场”中操作统计数量
             */
            if (verifyType == OperationMethod.None)
            {
                return;
            }
            if (!time.HasValue)
            {
                time = DateTime.Now;
            }
            long createTimeCount = Mc.Util.TimeHelper.GetAppointDaysNumber(time.Value);

            //核销
            Func<long, long, long, long, long, string, StatisticsType, int, Task<DailyVerifyStatisticsV2>> func_dvs = dvsRepAsync.Statistics;
            Func<long, long, long, long, string, StatisticsType, int, Task<TotalVerifyStatisticsV2>> func_tvs = tvsRepAsync.Statistics;
            if (type == 2)
            {
                //撤销核销
                func_dvs = dvsRepAsync.CancelStatistics;
                func_tvs = tvsRepAsync.CancelStatistics;
            }
            if (verifyType == OperationMethod.Mall)  //商场统计
            {
                StatisticsType sType = StatisticsType.Mall;
                #region 每日核销统计
                //1. 商场每日 核销/撤销核销
                await func_dvs(mallID, 0, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                //2. 商场下的券模板每日 核销/撤销核销
                await func_dvs(mallID, 0, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                #endregion
                #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
                await func_tvs(mallID, 0, 0, operaID, operaName, sType, statisticCount);
                await func_tvs(mallID, 0, cvrID, operaID, operaName, sType, statisticCount);
                #endregion
            }
            else if (verifyType == OperationMethod.Shop && shopID > 0)   //商户统计
            {
                StatisticsType sType = StatisticsType.Shop;
                #region 每日核销统计
                //1. 商场下的商户每日 核销/撤销核销
                await func_dvs(mallID, shopID, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                //2. 商场下的商户下的券模板每日 核销/撤销核销
                await func_dvs(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                #endregion
                #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
                await func_tvs(mallID, shopID, 0, operaID, operaName, sType, statisticCount);
                await func_tvs(mallID, shopID, cvrID, operaID, operaName, sType, statisticCount);
                #endregion
            }
            StatisticsType sumType = StatisticsType.MallShopSum;
            #region 每日核销统计
            await func_dvs(mallID, 0, 0, createTimeCount, operaID, operaName, sumType, statisticCount);
            await func_dvs(mallID, 0, cvrID, createTimeCount, operaID, operaName, sumType, statisticCount);
            #endregion
            #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
            await func_tvs(mallID, 0, 0, operaID, operaName, sumType, statisticCount);
            await func_tvs(mallID, 0, cvrID, operaID, operaName, sumType, statisticCount);
            #endregion
        }
        #endregion

        //#region 发券统计查询相关接口

        //#region 根据条件查询并展示发券统计列表（分页）
        ///// <summary>
        ///// 根据条件查询并展示发券统计列表（分页）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetSendStatisticsListModel>> GetSendStatisticsList(GetSendStatisticsListParam request)
        //{
        //    APIResponse<GetSendStatisticsListModel> response = new APIResponse<GetSendStatisticsListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.PageIndex <= 0 || request.PageSize <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    var projection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Subtitle).Include(x => x.Type);
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter;
        //    List<CardVoucherRule> cvrList = null;

        //    #region 根据券名称模糊查询
        //    if (!string.IsNullOrWhiteSpace(request.Name))
        //    {
        //        var filter = cvrFilter.Where(x => x.State == State.Normal && x.Name.Contains(request.Name));
        //        cvrList = await cvrRepAsync.GetListAsync(filter: filter, projection: projection);
        //        if (cvrList == null || cvrList.Count == 0)
        //        {
        //            response.Code = ClientCode.APIClientCode.DataIsNull;
        //            response.Message = response.Code.Description();
        //            return response;
        //        }
        //    }
        //    #endregion

        //    #region 获取满足条件的发券总统计列表
        //    StatisticsType sType = GetSType(request.ShopID);
        //    var tscsSort = TotalSCStatisticsRepositoryAsync.Sort.Descending(x => x.UpdateTime);
        //    var tscsFilter = TotalSCStatisticsRepositoryAsync.Filter.Where(x => x.StatisticsType == sType && x.MallID == request.MallID && x.ShopID == request.ShopID);
        //    if (cvrList != null && cvrList.Count > 0)
        //    {
        //        var cvrIDs = cvrList.Select(x => x.ID);
        //        tscsFilter = TotalSCStatisticsRepositoryAsync.Filter.And(tscsFilter, TotalSCStatisticsRepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.CVRID)));
        //    }
        //    var skipCount = request.PageSize * (request.PageIndex - 1);
        //    var tscsList = await tscsRepAsync.GetListAsync(filter: tscsFilter, sort: tscsSort, limit: request.PageSize, skip: skipCount);
        //    if (tscsList == null || tscsList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 如果未使用券名称查询，则需要获取统计数据对应的券模板信息
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        var cvrIDs = tscsList.Select(x => x.CVRID);
        //        var filter = cvrFilter.Where(x => cvrIDs.Contains(x.ID));
        //        cvrList = await cvrRepAsync.GetListAsync(filter: filter, projection: projection);
        //        if (cvrList == null || cvrList.Count == 0)
        //        {
        //            response.Code = ClientCode.APIClientCode.DataError;
        //            response.Message = response.Code.Description();
        //            return response;
        //        }
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = new GetSendStatisticsListModel();
        //    response.Data.GetSendStatisticsOutList = new List<GetSendStatisticsList_Out>();
        //    foreach (var item in tscsList)
        //    {
        //        var cvr = cvrList.FirstOrDefault(x => x.ID == item.CVRID);
        //        if (cvr == null)
        //        {
        //            continue;
        //        }
        //        GetSendStatisticsList_Out model = new GetSendStatisticsList_Out()
        //        {
        //            CVRID = cvr.ID,
        //            Name = cvr.Name,
        //            SubTitle = cvr.Subtitle,
        //            Type = cvr.Type
        //        };
        //        response.Data.GetSendStatisticsOutList.Add(model);
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion 根据条件查询并展示发券统计列表

        //#region 券发放统计明细（分页，每日发放明细）
        ///// <summary>
        ///// 券发放统计明细（分页，每日发放明细）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetDetailSendStatisticsListModel>> GetDetailSendStatisticsList(GetDetailSendStatisticsListParam request)
        //{
        //    APIResponse<GetDetailSendStatisticsListModel> response = new APIResponse<GetDetailSendStatisticsListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.CVRID <= 0 || request.PageIndex <= 0 || request.PageSize <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 发券方判断
        //    OperationMethod sendType = OperationMethod.Mall;
        //    if (request.ShopID > 0)
        //    {
        //        sendType = OperationMethod.Shop;
        //    }
        //    #endregion

        //    #region 获取对应券信息
        //    List<CardVoucherInfo> cviList = null;
        //    if (OpenEs)
        //    {
        //        cviList = await cviRepAsync_ES.GetDetailSendList(request.MallID, request.ShopID, request.CVRID, sendType, request.StartTime, request.EndTime, request.PageSize, request.PageIndex);
        //    }
        //    else
        //    {
        //        var cviProjection = CardVoucherInfoRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.CardVoucherRuleID).Include(x => x.Name)
        //        .Include(x => x.Type).Include(x => x.UserName).Include(x => x.NickName).Include(x => x.CreateTime);
        //        var cviSort = CardVoucherInfoRepositoryAsync.Sort.Descending(x => x.CreateTime);
        //        var cviFilter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.SendType == sendType && x.MallID == request.MallID
        //        && x.SendShopID == request.ShopID && x.CardVoucherRuleID == request.CVRID);
        //        #region 指定时间间隔
        //        if (request.StartTime.HasValue && request.EndTime.HasValue)
        //        {
        //            cviFilter = CardVoucherInfoRepositoryAsync.Filter.And(cviFilter, CardVoucherInfoRepositoryAsync.Filter.Where(x => x.CreateTime >= request.StartTime
        //            && x.CreateTime <= request.EndTime));
        //        }
        //        #endregion
        //        cviList = await cviRepAsync.GetListAsync(filter: cviFilter, projection: cviProjection, sort: cviSort, limit: request.PageSize, skip: request.PageSize * (request.PageIndex - 1));
        //    }

        //    #endregion

        //    #region 按每日的日期处理发放券列表
        //    if (cviList == null || cviList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    var cviDic = cviList.GroupBy(x => x.CreateTime.ToString("yyyy-MM-dd")).ToDictionary(x => x.Key);
        //    #endregion

        //    #region 获取对应的券模板
        //    var cvrProjection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Subtitle);
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => x.ID == request.CVRID);
        //    var cvr = await cvrRepAsync.GetAsync(filter: cvrFilter, projection: cvrProjection);
        //    if (cvr == null || cvr.ID <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = new GetDetailSendStatisticsListModel();
        //    response.Data.GetDetailSendStatisticsDic = new Dictionary<string, List<GetDetailSendStatisticsList_Out>>();
        //    foreach (var dicKey in cviDic.Keys)
        //    {
        //        response.Data.GetDetailSendStatisticsDic.Add(dicKey, new List<GetDetailSendStatisticsList_Out>());
        //        foreach (var dicValue in cviDic[dicKey])
        //        {
        //            GetDetailSendStatisticsList_Out outModel = new GetDetailSendStatisticsList_Out()
        //            {
        //                CouponID = dicValue.ID,
        //                CVRID = dicValue.CardVoucherRuleID,
        //                CreateTime = dicValue.CreateTime,
        //                Name = dicValue.Name,
        //                NickName = !string.IsNullOrWhiteSpace(dicValue.NickName) ? dicValue.NickName : dicValue.UserName,
        //                Type = dicValue.Type,
        //                SubTitle = cvr.Subtitle
        //            };
        //            response.Data.GetDetailSendStatisticsDic[dicKey].Add(outModel);
        //        }
        //    }
        //    #endregion

        //    return response;
        //}

        //#endregion

        //#region 券发放数量统计（分页，每日/每月发放数量）
        ///// <summary>
        ///// 券发放统计数量（分页，每日/每月 数量统计）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCountSendStatisticsListModel>> GetCountSendStatisticsList(GetCountSendStatisticsListParam request)
        //{
        //    APIResponse<GetCountSendStatisticsListModel> response = new APIResponse<GetCountSendStatisticsListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.CVRID <= 0 || request.MallID <= 0 || request.PageSize <= 0 || request.PageIndex <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取对应的券模板
        //    var cvrProjection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Subtitle).Include(x => x.Type);
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => x.ID == request.CVRID);
        //    var cvr = await cvrRepAsync.GetAsync(filter: cvrFilter, projection: cvrProjection);
        //    if (cvr == null || cvr.ID <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 统计类别处理
        //    StatisticsType sType = GetSType(request.ShopID);
        //    #endregion

        //    #region 获取该券模板总的发券量
        //    var totalS = await tscsRepAsync.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.StatisticsType == sType && x.CVRID == request.CVRID);
        //    if (totalS == null)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    response.Data = new GetCountSendStatisticsListModel()
        //    {
        //        CVRID = request.CVRID,
        //        Name = cvr.Name,
        //        Subtitle = cvr.Subtitle,
        //        Type = cvr.Type,
        //        TotalCount = totalS.Count
        //    };
        //    #endregion

        //    #region 获取 每日/每月 发券量列表
        //    if (request.Type == 1)
        //    {
        //        response.Data.GetCountSendStatisticsOutList = await GetSendDailyCountList(request, sType);
        //    }
        //    else if (request.Type == 2)
        //    {
        //        response.Data.GetCountSendStatisticsOutList = await GetSendMonthCountList(request, sType);
        //    }
        //    if (response.Data.GetCountSendStatisticsOutList != null)
        //    {
        //        response.Data.GetCountSendStatisticsOutList.Reverse();
        //    }
        //    #endregion

        //    return response;

        //}

        ///// <summary>
        ///// 获取每月发券量统计-分页
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="sType">统计类别</param>
        ///// <returns></returns>
        //private async Task<List<GetCountSendStatisticsList_Out>> GetSendMonthCountList(GetCountSendStatisticsListParam request, StatisticsType sType)
        //{
        //    var nowTime = DateTime.Now;
        //    //时间格式
        //    var timeFormat = "yyyy-MM";

        //    #region 开始时间和结束时间处理
        //    var startTime = DateTimeBusiness.GetMonthTime(nowTime.AddMonths(-((request.PageIndex * request.PageSize) - 1)), 1);
        //    var endTime = DateTimeBusiness.GetMonthTime(nowTime.AddMonths(-((request.PageIndex - 1) * request.PageSize)), 2);
        //    #endregion

        //    #region 获取对应发券统计列表
        //    var filter = DailySCStatisticsRepositoryAsync.Filter.Where(x => x.StatisticsType == sType && x.MallID == request.MallID
        //    && x.ShopID == request.ShopID && x.CVRID == request.CVRID && x.CreateTime >= startTime && x.CreateTime <= endTime);
        //    var sort = DailySCStatisticsRepositoryAsync.Sort.Descending(x => x.CreateTimeCount);
        //    //var skipCount = (request.PageIndex - 1) * request.PageSize;
        //    //var monthList = await dscsRepAsync.GetListAsync(filter: filter, sort: sort, limit: request.PageSize);
        //    var monthList = await dscsRepAsync.GetListAsync(filter: filter, sort: sort);
        //    Dictionary<string, IGrouping<string, DailySendCouponStatistics>> monthDic = null;
        //    if (monthList != null && monthList.Count > 0)
        //    {
        //        monthDic = monthList.GroupBy(x => x.CreateTime.ToString(timeFormat)).ToDictionary(x => x.Key);
        //    }
        //    #endregion

        //    #region 按月份聚合
        //    var data = new List<GetCountSendStatisticsList_Out>();
        //    do
        //    {
        //        GetCountSendStatisticsList_Out model = new GetCountSendStatisticsList_Out()
        //        {
        //            DateString = startTime.ToString(timeFormat),
        //            SendCount = 0
        //        };
        //        data.Add(model);
        //        if (monthDic != null && monthDic.ContainsKey(model.DateString))
        //        {
        //            model.SendCount = monthDic[model.DateString].Sum(x => x.Count);
        //        }
        //        startTime = startTime.AddMonths(1);

        //    } while (startTime <= endTime);
        //    #endregion

        //    return data;
        //}

        ///// <summary>
        ///// 获取每日发券量统计-分页
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="sType">统计类别</param>
        ///// <returns></returns>
        //private async Task<List<GetCountSendStatisticsList_Out>> GetSendDailyCountList(GetCountSendStatisticsListParam request, StatisticsType sType)
        //{
        //    var nowTime = DateTime.Now;
        //    //时间格式
        //    var timeFormat = "yyyy-MM-dd";

        //    #region 开始时间和结束时间处理
        //    var startTime = DateTimeBusiness.GetDailyTime(nowTime.AddDays(-((request.PageIndex * request.PageSize) - 1)), 1);
        //    var endTime = DateTimeBusiness.GetDailyTime(nowTime.AddDays(-((request.PageIndex - 1) * request.PageSize)), 2);
        //    #endregion

        //    #region 获取对应发券统计列表
        //    var filter = DailySCStatisticsRepositoryAsync.Filter.Where(x => x.StatisticsType == sType && x.MallID == request.MallID
        //    && x.ShopID == request.ShopID && x.CVRID == request.CVRID && x.CreateTime >= startTime && x.CreateTime <= endTime);
        //    var sort = DailySCStatisticsRepositoryAsync.Sort.Descending(x => x.CreateTimeCount);
        //    //var skipCount = (request.PageIndex - 1) * request.PageSize;
        //    var dailyList = await dscsRepAsync.GetListAsync(filter: filter, sort: sort, limit: request.PageSize);
        //    #endregion

        //    #region 拼接结果集
        //    var data = new List<GetCountSendStatisticsList_Out>();
        //    do
        //    {
        //        GetCountSendStatisticsList_Out model = new GetCountSendStatisticsList_Out()
        //        {
        //            DateString = startTime.ToString(timeFormat),
        //            SendCount = 0
        //        };
        //        data.Add(model);
        //        if (dailyList != null && dailyList.Count > 0)
        //        {
        //            long createTimeCount = Mc.Util.TimeHelper.GetAppointDaysNumber(startTime);
        //            var dailyInfo = dailyList.FirstOrDefault(x => x.CreateTimeCount == createTimeCount);
        //            if (dailyInfo != null)
        //            {
        //                model.SendCount = dailyInfo.Count;
        //            }
        //        }
        //        startTime = startTime.AddDays(1);

        //    } while (startTime <= endTime);
        //    #endregion

        //    return data;
        //}
        //#endregion

        //#endregion 发券统计查询相关接口

        //#region 核销统计查询相关接口

        //#region 获取券核销统计列表（分页，支持按照券名称来查询）
        ///// <summary>
        ///// 获取券核销统计列表（分页，支持按照券名称来查询）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetUseStatisticsListModel>> GetUseStatisticsList(GetUseStatisticsListParam request)
        //{
        //    APIResponse<GetUseStatisticsListModel> response = new APIResponse<GetUseStatisticsListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.PageIndex <= 0 || request.PageSize <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    var projection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Subtitle).Include(x => x.Type);
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter;
        //    List<CardVoucherRule> cvrList = null;

        //    #region 根据券名称模糊查询
        //    if (!string.IsNullOrWhiteSpace(request.Name))
        //    {
        //        var filter = cvrFilter.Where(x => x.MallID == request.MallID && x.State == State.Normal && x.Name.Contains(request.Name));
        //        cvrList = await cvrRepAsync.GetListAsync(filter: filter, projection: projection);
        //        if (cvrList == null || cvrList.Count == 0)
        //        {
        //            response.Code = ClientCode.APIClientCode.DataIsNull;
        //            response.Message = response.Code.Description();
        //            return response;
        //        }
        //    }
        //    #endregion

        //    #region 获取满足条件的核销总统计列表
        //    StatisticsType sType = GetSType(request.ShopID);
        //    var tvsSort = TotalVerifyStatisticsV2RepositoryAsync.Sort.Descending(x => x.UpdateTime);
        //    var tvsFilter = TotalVerifyStatisticsV2RepositoryAsync.Filter.Where(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.StatisticsType == sType && x.CVRID > 0);
        //    if (cvrList != null && cvrList.Count > 0)
        //    {
        //        var cvrIDs = cvrList.Select(x => x.ID);
        //        tvsFilter = TotalVerifyStatisticsV2RepositoryAsync.Filter.And(tvsFilter, TotalVerifyStatisticsV2RepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.CVRID)));
        //    }
        //    var skipCount = request.PageSize * (request.PageIndex - 1);
        //    var tvsList = await tvsRepAsync.GetListAsync(filter: tvsFilter, sort: tvsSort, limit: request.PageSize, skip: skipCount);
        //    if (tvsList == null || tvsList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 如果未使用券名称查询，则需要获取统计数据对应的券模板信息
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        var cvrIDs = tvsList.Select(x => x.CVRID);
        //        var filter = cvrFilter.Where(x => cvrIDs.Contains(x.ID));
        //        cvrList = await cvrRepAsync.GetListAsync(filter: filter, projection: projection);
        //        if (cvrList == null || cvrList.Count == 0)
        //        {
        //            response.Code = ClientCode.APIClientCode.DataError;
        //            response.Message = response.Code.Description();
        //            return response;
        //        }
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = new GetUseStatisticsListModel();
        //    response.Data.GetUseStatisticsOutList = new List<GetUseStatisticsList_Out>();
        //    foreach (var item in tvsList)
        //    {
        //        var cvr = cvrList.FirstOrDefault(x => x.ID == item.CVRID);
        //        if (cvr == null)
        //        {
        //            continue;
        //        }
        //        GetUseStatisticsList_Out model = new GetUseStatisticsList_Out()
        //        {
        //            CVRID = cvr.ID,
        //            Name = cvr.Name,
        //            SubTitle = cvr.Subtitle,
        //            Type = cvr.Type
        //        };
        //        response.Data.GetUseStatisticsOutList.Add(model);
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion 获取券核销统计列表（分页，支持按照券名称来查询）

        //#region 券核销统计数量（分页，每日/每月 数量统计）
        ///// <summary>
        ///// 券核销统计数量（分页，每日/每月 数量统计）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCountUseStatisticsListModel>> GetCountUseStatisticsList(GetCountUseStatisticsListParam request)
        //{
        //    APIResponse<GetCountUseStatisticsListModel> response = new APIResponse<GetCountUseStatisticsListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.CVRID <= 0 || request.MallID <= 0 || request.PageSize <= 0 || request.PageIndex <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取对应的券模板
        //    var cvrProjection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Subtitle).Include(x => x.Type);
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => x.ID == request.CVRID);
        //    var cvr = await cvrRepAsync.GetAsync(filter: cvrFilter, projection: cvrProjection);
        //    if (cvr == null || cvr.ID <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 统计类别处理
        //    StatisticsType sType = GetSType(request.ShopID);
        //    #endregion

        //    #region 获取该券模板总的核销量
        //    var totalS = await tvsRepAsync.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.StatisticsType == sType && x.CVRID == request.CVRID);
        //    if (totalS == null)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    response.Data = new GetCountUseStatisticsListModel()
        //    {
        //        CVRID = request.CVRID,
        //        Name = cvr.Name,
        //        Subtitle = cvr.Subtitle,
        //        Type = cvr.Type,
        //        TotalCount = totalS.Count - totalS.CancelCount
        //    };
        //    #endregion

        //    #region 获取 每日/每月 核销量列表
        //    if (request.Type == 1)
        //    {
        //        response.Data.GetCountUseStatisticsOutList = await GetUseDailyCountList(request, sType);
        //    }
        //    else if (request.Type == 2)
        //    {
        //        response.Data.GetCountUseStatisticsOutList = await GetUseMonthCountList(request, sType);
        //    }
        //    if (response.Data.GetCountUseStatisticsOutList != null)
        //    {
        //        response.Data.GetCountUseStatisticsOutList.Reverse();
        //    }
        //    #endregion

        //    return response;
        //}

        ///// <summary>
        ///// 获取每月核销量统计-分页
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="sType">统计类别</param>
        ///// <returns></returns>
        //private async Task<List<GetCountUseStatisticsList_Out>> GetUseMonthCountList(GetCountUseStatisticsListParam request, StatisticsType sType)
        //{
        //    var nowTime = DateTime.Now;
        //    //时间格式
        //    var timeFormat = "yyyy-MM";

        //    #region 开始时间和结束时间处理
        //    var startTime = DateTimeBusiness.GetMonthTime(nowTime.AddMonths(-((request.PageIndex * request.PageSize) - 1)), 1);
        //    var endTime = DateTimeBusiness.GetMonthTime(nowTime.AddMonths(-((request.PageIndex - 1) * request.PageSize)), 2);
        //    #endregion

        //    #region 获取对应发券统计列表
        //    var filter = DailyVerifyStatisticsV2RepositoryAsync.Filter.Where(x => x.StatisticsType == sType && x.MallID == request.MallID
        //    && x.ShopID == request.ShopID && x.CVRID == request.CVRID && x.CreateTime >= startTime && x.CreateTime <= endTime);
        //    var sort = DailyVerifyStatisticsV2RepositoryAsync.Sort.Descending(x => x.CreateTimeCount);
        //    //var skipCount = (request.PageIndex - 1) * request.PageSize;
        //    var monthList = await dvsRepAsync.GetListAsync(filter: filter, sort: sort);
        //    Dictionary<string, IGrouping<string, DailyVerifyStatisticsV2>> monthDic = null;
        //    if (monthList != null && monthList.Count > 0)
        //    {
        //        monthDic = monthList.GroupBy(x => x.CreateTime.ToString(timeFormat)).ToDictionary(x => x.Key);
        //    }
        //    #endregion

        //    #region 按月份聚合
        //    var data = new List<GetCountUseStatisticsList_Out>();
        //    do
        //    {
        //        GetCountUseStatisticsList_Out model = new GetCountUseStatisticsList_Out()
        //        {
        //            DateString = startTime.ToString(timeFormat),
        //            //SendCount = 0
        //        };
        //        data.Add(model);
        //        if (monthDic != null && monthDic.ContainsKey(model.DateString))
        //        {
        //            model.VeriCount = monthDic[model.DateString].Sum(x => (x.Count - x.CancelCount));
        //        }
        //        startTime = startTime.AddMonths(1);

        //    } while (startTime <= endTime);
        //    #endregion

        //    return data;
        //}

        ///// <summary>
        ///// 获取每日核销量统计-分页
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="sType">统计类别</param>
        ///// <returns></returns>
        //private async Task<List<GetCountUseStatisticsList_Out>> GetUseDailyCountList(GetCountUseStatisticsListParam request, StatisticsType sType)
        //{
        //    var nowTime = DateTime.Now;
        //    //时间格式
        //    var timeFormat = "yyyy-MM-dd";

        //    #region 开始时间和结束时间处理
        //    var startTime = DateTimeBusiness.GetDailyTime(nowTime.AddDays(-((request.PageIndex * request.PageSize) - 1)), 1);
        //    var endTime = DateTimeBusiness.GetDailyTime(nowTime.AddDays(-((request.PageIndex - 1) * request.PageSize)), 2);
        //    #endregion

        //    #region 获取对应发券统计列表
        //    var filter = DailyVerifyStatisticsV2RepositoryAsync.Filter.Where(x => x.StatisticsType == sType && x.MallID == request.MallID
        //    && x.ShopID == request.ShopID && x.CVRID == request.CVRID && x.CreateTime >= startTime && x.CreateTime <= endTime);
        //    var sort = DailyVerifyStatisticsV2RepositoryAsync.Sort.Descending(x => x.CreateTimeCount);
        //    //var skipCount = (request.PageIndex - 1) * request.PageSize;
        //    var dailyList = await dvsRepAsync.GetListAsync(filter: filter, sort: sort, limit: request.PageSize);
        //    #endregion

        //    #region 拼接结果集
        //    var data = new List<GetCountUseStatisticsList_Out>();
        //    do
        //    {
        //        GetCountUseStatisticsList_Out model = new GetCountUseStatisticsList_Out()
        //        {
        //            DateString = startTime.ToString(timeFormat),
        //            //SendCount = 0
        //        };
        //        data.Add(model);
        //        if (dailyList != null && dailyList.Count > 0)
        //        {
        //            long createTimeCount = Mc.Util.TimeHelper.GetAppointDaysNumber(startTime);
        //            var dailyInfo = dailyList.FirstOrDefault(x => x.CreateTimeCount == createTimeCount);
        //            if (dailyInfo != null)
        //            {
        //                model.VeriCount = dailyInfo.Count - dailyInfo.CancelCount;
        //            }
        //        }
        //        startTime = startTime.AddDays(1);

        //    } while (startTime <= endTime);
        //    #endregion

        //    return data;
        //}

        //#endregion 券核销统计数量（分页，每日/每月 数量统计）

        //#region 撤销核销记录列表（分页）
        ///// <summary>
        ///// 撤销核销记录列表（分页）
        ///// 核销方为此商户or商场的券的撤销记录（按操作时间倒叙排列）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCancelUseListModel>> GetCancelUseList(GetCancelUseListParam request)
        //{
        //    APIResponse<GetCancelUseListModel> response = new APIResponse<GetCancelUseListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.PageIndex <= 0 || request.PageSize <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 查询撤销核销记录列表
        //    /*
        //     * 商场进入时，ShopID=0，所以撤销核销不需要“操作方”
        //     * 此处查询的是：商户or商场核销的券中，又被撤销过的记录列表
        //     */
        //    List<CouponLifeCycle> clcList = null;
        //    if (OpenEs)
        //    {
        //        clcList = await clcRepAsync_ES.GetCancelUseList(request.MallID, request.ShopID, CouponChangeType.CancelVerification, request.PageSize, request.PageIndex);
        //    }
        //    else
        //    {
        //        var clcfilter = CouponLifeCycleRepositoryAsync.Filter.Where(x => x.MallID == request.MallID && x.ShopID == request.ShopID
        //        && x.ChangeType == CouponChangeType.CancelVerification);
        //        var clcprojection = CouponLifeCycleRepositoryAsync.Projection.Include(x => x.CardVoucherInfoID).Include(x => x.CardVoucherRuleID)
        //            .Include(x => x.ChangeTime);
        //        var clcSort = CouponLifeCycleRepositoryAsync.Sort.Descending(x => x.ChangeTime);
        //        var skipCount = (request.PageIndex - 1) * request.PageSize;

        //        clcList = await clcRepAsync.GetListAsync(filter: clcfilter, projection: clcprojection, sort: clcSort, limit: request.PageSize, skip: skipCount);
        //    }

        //    if (clcList == null || clcList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 查询其对应的券和券模板基本信息
        //    var cviIDs = clcList.Select(x => x.CardVoucherInfoID);
        //    var cvifilter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.MallID == request.MallID && cviIDs.Contains(x.ID));
        //    var cviprojection = CardVoucherInfoRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Mobile).Include(x => x.Type)
        //        .Include(x => x.Name).Include(x => x.OperatorName);
        //    var cviList = await cviRepAsync.GetListAsync(filter: cvifilter, projection: cviprojection);

        //    var cvrIDs = clcList.Select(x => x.CardVoucherRuleID);
        //    var cvrfilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.ID) && x.MallID == request.MallID);
        //    var cvrprojection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Subtitle);
        //    var cvrList = await cvrRepAsync.GetListAsync(filter: cvrfilter, projection: cvrprojection);

        //    if (cviList == null || cviList.Count == 0 || cvrList == null || cvrList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = new GetCancelUseListModel();
        //    response.Data.GetCancelUseOutList = new List<GetCancelUseList_Out>();
        //    foreach (var clc in clcList)
        //    {
        //        var cvi = cviList.FirstOrDefault(x => x.ID == clc.CardVoucherInfoID);
        //        var cvr = cvrList.FirstOrDefault(x => x.ID == clc.CardVoucherRuleID);
        //        if (cvi == null || cvr == null)
        //        {
        //            continue;
        //        }
        //        response.Data.GetCancelUseOutList.Add(new GetCancelUseList_Out()
        //        {
        //            CVIID = clc.CardVoucherInfoID,
        //            CVRID = clc.CardVoucherRuleID,
        //            ChangeTime = clc.ChangeTime,
        //            Name = cvi.Name,
        //            Type = cvi.Type,
        //            Mobile = cvi.Mobile,
        //            SubTitle = cvr.Subtitle,
        //            OperatorName = cvi.OperatorName
        //        });
        //    }
        //    #endregion

        //    return response;
        //}

        //#endregion 撤销核销记录列表（分页）

        //#region 核销明细列表
        ///// <summary>
        ///// 核销明细列表 分页，按核销时间倒叙排列
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetUseDetailListModel>> GetUseDetailList(GetUseDetailListParam request)
        //{
        //    APIResponse<GetUseDetailListModel> response = new APIResponse<GetUseDetailListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.PageSize <= 0 || request.PageIndex < 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 核销方判断
        //    VerificationType veriType = VerificationType.MallVerification;
        //    if (request.ShopID > 0)
        //    {
        //        veriType = VerificationType.ShopVerification;
        //    }
        //    #endregion

        //    #region 获取对应券信息
        //    List<CardVoucherInfo> cviList = null;
        //    if (OpenEs)
        //    {
        //        cviList = await cviRepAsync_ES.GetUseDetailList(request.MallID, request.ShopID, veriType, request.CVRID, request.VCode, request.StartTime, request.EndTime, request.PageSize, request.PageIndex);
        //    }
        //    else
        //    {
        //        cviList = await cviRepAsync.GetUseDetailList(request.MallID, request.ShopID, veriType, request.CVRID, request.VCode, request.StartTime, request.EndTime, request.PageSize, request.PageIndex);
        //    }
        //    if (cviList == null || cviList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取对应的券模板
        //    var cvrIDs = cviList.Select(x => x.CardVoucherRuleID);
        //    var cvrProjection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.Subtitle);
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.ID) && x.MallID == request.MallID);
        //    DateTime nowTime3 = DateTime.Now;
        //    var cvrList = await cvrRepAsync.GetListAsync(filter: cvrFilter, projection: cvrProjection);
        //    DateTime nowTime4 = DateTime.Now;
        //    Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("cvrRepAsync.GetListAsync time：", (nowTime4 - nowTime3).Milliseconds);
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = new GetUseDetailListModel { GetUseDetailOutList = new List<GetUseDetailList_Out>() };
        //    foreach (var cvi in cviList)
        //    {
        //        var cvr = cvrList.FirstOrDefault(x => x.ID == cvi.CardVoucherRuleID);
        //        if (cvr == null)
        //        {
        //            continue;
        //        }
        //        response.Data.GetUseDetailOutList.Add(new GetUseDetailList_Out()
        //        {
        //            CVRID = cvr.ID,
        //            Mobile = cvi.Mobile,
        //            Name = cvi.Name,
        //            SubTitle = cvr.Subtitle,
        //            Type = cvi.Type,
        //            VCode = cvi.VCode,
        //            VeriTime = cvi.OperatorTime,
        //            OperatorName = cvi.OperatorName
        //        });
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion 核销明细列表

        //#endregion

        //#region 统计类别判断
        ///// <summary>
        ///// 获取统计类别
        ///// </summary>
        ///// <param name="sid">商户ID</param>
        ///// <returns></returns>
        //private StatisticsType GetSType(long sid)
        //{
        //    StatisticsType sType = StatisticsType.Mall;
        //    if (sid > 0)
        //    {
        //        sType = StatisticsType.Shop;
        //    }
        //    return sType;
        //}
        //#endregion
    }
}
