using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity.Log;
//using Mc.CardVoucher.MP.Service.Statistics;
using Mc.CardVoucher.MP.Business;
using System.Diagnostics;
using MongoDB.Repository;
using Mc.CardVoucher.MP.Repository.Statistics;

namespace Mc.CardVoucher.TaskService.Statistics
{
    ///// <summary>
    ///// 按照2.0的核销统计来刷数据
    ///// 将老版的券数据刷进新的核销统计表中
    ///// </summary>
    //public class VerifyStatisticsService
    //{
    //    #region 卡券信息-异步仓储

    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync cviRep = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

    //    /// <summary>
    //    /// 券生命周期表-异步仓储
    //    /// </summary>
    //    private CouponLifeCycleRepositoryAsync coRep = RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

    //    /// <summary>
    //    /// 每日核销统计V2-异步仓储
    //    /// </summary>
    //    private DailyVerifyStatisticsV2RepositoryAsync dvsV2Rep = RepositoryContainer.Resolve<DailyVerifyStatisticsV2RepositoryAsync>();

    //    /// <summary>
    //    /// 累计核销统计V2-异步仓储
    //    /// </summary>
    //    private TotalVerifyStatisticsV2RepositoryAsync tvsV2Rep = RepositoryContainer.Resolve<TotalVerifyStatisticsV2RepositoryAsync>();

    //    #endregion

    //    #region GetInstance
    //    private static readonly Lazy<VerifyStatisticsService> _lazy = new Lazy<VerifyStatisticsService>(() => { return new VerifyStatisticsService(); });
    //    public static VerifyStatisticsService GetInstance
    //    {
    //        get
    //        {
    //            return _lazy.Value;
    //        }
    //    }
    //    private VerifyStatisticsService() { }
    //    #endregion

    //    private int pageSize = 5000;

    //    //MallID_ShopID_CVRID_StatisticsType_createTimeCount
    //    string keyFromat_Daily = "{0}_{1}_{2}_{3}_{4}";
    //    //MallID_ShopID_CVRID_StatisticsType
    //    string keyFromat_Total = "{0}_{1}_{2}_{3}";

    //    /// <summary>
    //    /// 卡券新版核销统计的数据补偿（按照新的核销统计方式补偿统计数据）
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task ComplementV2VerifyStatistics()
    //    {
    //        Stopwatch sw = new Stopwatch();
    //        #region 提示及输入检查
    //        Console.WriteLine("此为卡券新版核销统计数据补偿模块，请您仔细阅读本模块的备注及相关操作说明");
    //        Console.WriteLine("此模块支持对指定商场做数据补偿，并在开始补偿前清除掉其已有的V2核销统计");
    //        Console.WriteLine("例：需要对10008商场的核销统计做数据补偿，则输入要补偿的商场ID为：10008，程序确认后，会自动先对10008已有的V2核销统计做清除，再做数据补偿");
    //        Console.WriteLine("还会对补偿的数据做生命周期补偿，前提是该券没有“核销”的生命周期，有则不管");
    //        Console.WriteLine("注：本操作不支持断点续写，开始数据补偿后请勿中止");
    //        //总共处理的数据条数
    //        var sumIndex = 0;
    //        writeMallID: Console.WriteLine("请输入您要做数据补偿的商场ID：（多个商场请用“,”分割，若不输入，则表示刷新所有商场）");
    //        var mallIDValue = Console.ReadLine();
    //        string[] mallArray = null;
    //        if (!string.IsNullOrWhiteSpace(mallIDValue))
    //        {
    //            mallArray = mallIDValue.Split(new string[1] { "," }, options: StringSplitOptions.RemoveEmptyEntries);
    //        }
    //        if (mallArray != null && mallArray.Length > 0)
    //        {
    //            Console.WriteLine("您本次要做数据补偿的商场拆分后是：");
    //            foreach (var mallID in mallArray)
    //            {
    //                Console.WriteLine(mallID);
    //            }
    //        }
    //        #endregion
    //        confirmOpt: Console.WriteLine("(开始操作前，会自动将所选商场的新版核销统计数据清空)确认清空新版相关商场的核销统计并做数据补偿操作吗？（y/n）");
    //        var confirm = Console.ReadLine();
    //        if (confirm.Equals("n", StringComparison.OrdinalIgnoreCase))
    //        {
    //            Console.WriteLine("已终止当前操作！！！");
    //            return;
    //        }
    //        else if (confirm.Equals("y", StringComparison.OrdinalIgnoreCase))
    //        {
    //            //清理要刷新的商场的核销统计（把原先不完整的V2统计数据给删除掉，重新统一刷新）
    //            await DeleteStatistics(mallArray);

    //            Console.WriteLine("开始做卡券V2核销数据补偿操作");
    //        }
    //        else
    //        {
    //            Console.WriteLine("未找到该操作命令");
    //            goto confirmOpt;
    //        }
    //        //当前核销时间
    //        var useNowTime = DateTime.Now;
    //        Console.WriteLine("本次查找的核销券数据中，只会找到核销时间小于等于当前时间（“{0}”）的，防止刷数据时有其它业务在操作，导致统计不准确", useNowTime);
    //        Console.WriteLine("");
    //        long couponID = 0;
    //        var nowTime = DateTime.Now;
    //        #region 获取需要处理的数据
    //        again: sw.Restart();
    //        //处于“已核销”状态
    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.UseState == Enum.UseCouponState.Used && x.OperatorTime <= useNowTime && x.ID > couponID);
    //        if (mallArray != null && mallArray.Length > 0)
    //        {
    //            var mallList = mallArray.Select(x => long.Parse(x)).ToList();
    //            var filterMall = CardVoucherInfoRepositoryAsync.Filter.Where(x => mallList.Contains(x.MallID));
    //            filter = CardVoucherInfoRepositoryAsync.Filter.And(filter, filterMall);
    //        }

    //        #region 已经刷过的商场此次不再刷
    //        //long[] mallNotArray = new long[] { 10024, 10070, 10032, 10059, 10201, 10023 };
    //        //var filterNotMall = CardVoucherInfoRepositoryAsync.Filter.Where(x => !mallNotArray.Contains(x.MallID));
    //        //filter = CardVoucherInfoRepositoryAsync.Filter.And(filter, filterNotMall);
    //        #endregion

    //        //var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.UseState == Enum.UseCouponState.Used && x.MallID == 10070);
    //        var projection = CardVoucherInfoRepositoryAsync.Projection.Include(nameof(CardVoucherInfo.ID))
    //            .Include(nameof(CardVoucherInfo.MallID))
    //            .Include(nameof(CardVoucherInfo.CardVoucherRuleID))
    //            .Include(nameof(CardVoucherInfo.Verification))
    //            .Include(nameof(CardVoucherInfo.VerificationSource))
    //            .Include(nameof(CardVoucherInfo.OperatorShopID))
    //            .Include(nameof(CardVoucherInfo.OperatorShopName))
    //            .Include(nameof(CardVoucherInfo.OperatorMallID))
    //            .Include(nameof(CardVoucherInfo.OperatorMallName))
    //            .Include(nameof(CardVoucherInfo.OperatorID))
    //            .Include(nameof(CardVoucherInfo.OperatorName))
    //            .Include(nameof(CardVoucherInfo.UserID))
    //            .Include(nameof(CardVoucherInfo.NickName))
    //            .Include(nameof(CardVoucherInfo.OperatorTime));
    //        var sort = CardVoucherInfoRepositoryAsync.Sort.Ascending(nameof(CardVoucherInfo.ID));
    //        var sumCount = await cviRep.CountAsync(filter: filter);
    //        var couponList = await cviRep.GetListAsync(filter: filter, projection: projection, sort: sort, limit: pageSize);
    //        if (couponList == null || couponList.Count == 0)
    //        {
    //            Console.WriteLine("未找到符合要求的卡券数据");
    //            goto writeMallID;
    //        }
    //        if (couponID == 0)
    //        {
    //            Console.WriteLine("共有“{0}”条数据需要处理，将会按照批次处理此所有数据，每批次处理的数据为：{1}", sumCount, pageSize);
    //        }
    //        couponID = couponList.Max(x => x.ID);

    //        var couponIds = couponList.Select(x => x.ID);
    //        var clcList = await coRep.GetListAsync(x => couponIds.Contains(x.CardVoucherInfoID)
    //        && (x.ChangeType == (Enum.CouponChangeType)11 || x.ChangeType == Enum.CouponChangeType.Use)
    //        , includeFieldExp: i => new { i.ID, i.CardVoucherInfoID });
    //        var clcDic = clcList != null && clcList.Count > 0 ? clcList.GroupBy(x => x.CardVoucherInfoID).ToDictionary(x => x.Key) : null;
    //        #endregion

    //        #region 按照新的规则处理核销统计数据
    //        List<CouponLifeCycle> coList = new List<CouponLifeCycle>();

    //        //每天的核销统计聚合
    //        Dictionary<string, VSDailyGroupModel> dailyDic = new Dictionary<string, VSDailyGroupModel>();
    //        //总的核销统计聚合
    //        Dictionary<string, VSTotalGroupModel> totalDic = new Dictionary<string, VSTotalGroupModel>();

    //        Console.WriteLine("开始处理本批次的数据...");
    //        foreach (var item in couponList)
    //        {
    //            //生成一条当前核销的数据到生命周期表中
    //            HandleClCList(item, clcDic, coList);
    //            //聚合 每日/累计 核销数量
    //            VSGroupHandle(item, dailyDic, totalDic);

    //            #region 废弃，改为多线程处理
    //            //var verifiType = CouponBusiness.GetOperaType(item.Verification);
    //            //await StatisticsService.GetInstance.VerifyStatistics_Count(item.MallID, item.OperatorShopID, item.CardVoucherRuleID, item.OperatorID, item.OperatorName, verifiType, time: item.OperatorTime);

    //            //sumIndex++;
    //            //index++;
    //            //if (index >= 300)
    //            //{
    //            //    Console.WriteLine("已处理{0}条数据", index);
    //            //    index = 0;
    //            //}

    //            //#region 生成一条当前核销的数据到生命周期表中
    //            ////已经有“核销”状态生命周期的话，则无需再次添加生命周期
    //            //if (clcDic != null && clcDic.ContainsKey(item.ID))
    //            //{
    //            //    continue;
    //            //}
    //            //var co = new CouponLifeCycle();
    //            //co.CardVoucherInfoID = item.ID;
    //            //co.CardVoucherRuleID = item.CardVoucherRuleID;
    //            //co.ChangeChannel = item.VerificationSource;
    //            //if (item.VerificationSource == Enum.CouponChangeChannelV2.PassWord)
    //            //{
    //            //    co.ChangePeopleID = item.UserID;
    //            //    co.ChangePeople = item.NickName;

    //            //}
    //            //else
    //            //{
    //            //    co.ChangePeopleID = item.OperatorID;
    //            //    co.ChangePeople = item.OperatorName;
    //            //}
    //            //co.ChangeType = Enum.CouponChangeType.Use;
    //            //co.UserID = item.UserID;
    //            //co.ChangePlatform = Enum.CouponChangePlatformV2.Web;
    //            //co.ChangeTime = item.OperatorTime;
    //            //co.MallID = item.MallID;
    //            //#region 核销方记录
    //            //co.OperationType = verifiType;
    //            //co.ShopID = item.OperatorShopID;
    //            //#endregion
    //            //coList.Add(co);
    //            //#endregion
    //            #endregion
    //        }
    //        //将聚合好的数据加入数据库中
    //        await HandleCVI(dailyDic, totalDic);

    //        sumIndex += couponList.Count;
    //        Console.WriteLine("开始将生命周期数据写入数据库中");
    //        if (coList.Count > 0)
    //        {
    //            await coRep.InsertBatchAsync(coList);
    //            Console.WriteLine("生命周期数据写入完毕");
    //        }
    //        else
    //        {
    //            Console.WriteLine("本次无生命周期数据需要处理");
    //        }
    //        sw.Stop();
    //        Console.WriteLine("本次流程完成，本次流程耗时{0}毫秒", sw.ElapsedMilliseconds);
    //        if (sumCount >= pageSize)
    //        {
    //            Console.WriteLine("开始处理下一批数据......");
    //            goto again;
    //        }
    //        Console.WriteLine("操作完成，恭喜您，数据已经全部处理完成，快去数据库中看看吧");

    //        var nowTime2 = DateTime.Now;
    //        TimeSpan ts = nowTime2 - nowTime;
    //        Console.WriteLine("总共处理了{0}条数据，共耗时{1}秒", sumIndex, ts.TotalSeconds);
    //        Console.WriteLine("感谢您的使用，再见！！！");
    //        #endregion
    //    }

    //    #region 废弃
    //    //private async Task HandleCVI(CardVoucherInfo item, Dictionary<long, IGrouping<long, CouponLifeCycle>> clcDic, List<CouponLifeCycle> coList)
    //    //{
    //    //    var verifiType = CouponBusiness.GetOperaType(item.Verification);
    //    //    await StatisticsService.GetInstance.VerifyStatistics(item.MallID, item.OperatorShopID, item.CardVoucherRuleID, verifiType, time: item.OperatorTime);
    //    //    //await StatisticsService.GetInstance.VerifyStatistics_Count(item.MallID, item.OperatorShopID, item.CardVoucherRuleID, item.OperatorID, item.OperatorName, verifiType, time: item.OperatorTime);
    //    //    //StatisticsService.GetInstance.VerifyStatistics_Count(item.MallID, item.OperatorShopID, item.CardVoucherRuleID, item.OperatorID, item.OperatorName, verifiType, time: item.OperatorTime).ConfigureAwait(false).GetAwaiter().GetResult();

    //    //    #region 生成一条当前核销的数据到生命周期表中
    //    //    //已经有“核销”状态生命周期的话，则无需再次添加生命周期
    //    //    if (clcDic != null && clcDic.ContainsKey(item.ID))
    //    //    {
    //    //        return;
    //    //    }
    //    //    var co = new CouponLifeCycle();
    //    //    co.CardVoucherInfoID = item.ID;
    //    //    co.CardVoucherRuleID = item.CardVoucherRuleID;
    //    //    co.ChangeChannel = item.VerificationSource;
    //    //    if (item.VerificationSource == Enum.CouponChangeChannelV2.PassWord)
    //    //    {
    //    //        co.ChangePeopleID = item.UserID;
    //    //        co.ChangePeople = item.NickName;

    //    //    }
    //    //    else
    //    //    {
    //    //        co.ChangePeopleID = item.OperatorID;
    //    //        co.ChangePeople = item.OperatorName;
    //    //    }
    //    //    co.ChangeType = Enum.CouponChangeType.Use;
    //    //    co.UserID = item.UserID;
    //    //    co.ChangePlatform = Enum.CouponChangePlatformV2.Web;
    //    //    co.ChangeTime = item.OperatorTime;
    //    //    co.MallID = item.MallID;
    //    //    #region 核销方记录
    //    //    co.OperationType = verifiType;
    //    //    co.ShopID = item.OperatorShopID;
    //    //    #endregion
    //    //    coList.Add(co);
    //    //    #endregion
    //    //}
    //    #endregion

    //    #region 清理要刷新的商场的核销统计（把原先不完整的V2统计数据给删除掉，重新统一刷新）
    //    /// <summary>
    //    /// 清理要刷新的商场的核销统计（把原先不完整的V2统计数据给删除掉，重新统一刷新）
    //    /// </summary>
    //    /// <param name="mallIDArray"></param>
    //    private async Task DeleteStatistics(string[] mallIDArray)
    //    {
    //        Console.WriteLine("开始做指定商场的新版核销数据清除操作");
    //        List<long> mallIDList = new List<long>();
    //        if (mallIDArray != null && mallIDArray.Length > 0)
    //        {
    //            mallIDList = mallIDArray.Select(x => long.Parse(x)).ToList();
    //        }

    //        var dvsFilter = DailyVerifyStatisticsV2RepositoryAsync.Filter.Where(x => true);
    //        var tvsFilter = TotalVerifyStatisticsV2RepositoryAsync.Filter.Where(x => true);
    //        if (mallIDList.Count > 0)
    //        {
    //            var dvsFilter2 = DailyVerifyStatisticsV2RepositoryAsync.Filter.Where(x => mallIDList.Contains(x.MallID));
    //            dvsFilter = DailyVerifyStatisticsV2RepositoryAsync.Filter.And(dvsFilter, dvsFilter2);

    //            var tvsFilter2 = TotalVerifyStatisticsV2RepositoryAsync.Filter.Where(x => mallIDList.Contains(x.MallID));
    //            tvsFilter = TotalVerifyStatisticsV2RepositoryAsync.Filter.And(tvsFilter, tvsFilter2);
    //        }
    //        var dvsCount = await dvsV2Rep.CountAsync(filter: dvsFilter);
    //        var tvsCount = await tvsV2Rep.CountAsync(filter: tvsFilter);
    //        Console.WriteLine("要清除的新版每日统计数据共“{0}”条", dvsCount);
    //        Console.WriteLine("要清除的总统计数据共“{0}”条", tvsCount);
    //        Console.WriteLine("开始清除新版核销统计数据......");
    //        await dvsV2Rep.DeleteManyAsync(filter: dvsFilter);
    //        await tvsV2Rep.DeleteManyAsync(filter: tvsFilter);
    //        Console.WriteLine("相关新版核销统计已全部清理完成");
    //    }
    //    #endregion

    //    #region 生成一条当前核销的数据到生命周期表中
    //    /// <summary>
    //    /// 生成一条当前核销的数据到生命周期表中
    //    /// </summary>
    //    /// <param name="item"></param>
    //    /// <param name="clcDic"></param>
    //    /// <param name="coList"></param>
    //    /// <param name="verifiType"></param>
    //    private void HandleClCList(CardVoucherInfo item, Dictionary<long, IGrouping<long, CouponLifeCycle>> clcDic, List<CouponLifeCycle> coList)
    //    {
    //        var verifiType = CouponBusiness.GetOperaType(item.Verification);
    //        #region 生成一条当前核销的数据到生命周期表中
    //        //已经有“核销”状态生命周期的话，则无需再次添加生命周期
    //        if (clcDic != null && clcDic.ContainsKey(item.ID))
    //        {
    //            return;
    //        }
    //        var co = new CouponLifeCycle();
    //        co.CardVoucherInfoID = item.ID;
    //        co.CardVoucherRuleID = item.CardVoucherRuleID;
    //        co.ChangeChannel = item.VerificationSource;
    //        if (item.VerificationSource == Enum.CouponChangeChannelV2.PassWord)
    //        {
    //            co.ChangePeopleID = item.UserID;
    //            co.ChangePeople = item.NickName;

    //        }
    //        else
    //        {
    //            co.ChangePeopleID = item.OperatorID;
    //            co.ChangePeople = item.OperatorName;
    //        }
    //        co.ChangeType = Enum.CouponChangeType.Use;
    //        co.UserID = item.UserID;
    //        co.ChangePlatform = Enum.CouponChangePlatformV2.Web;
    //        co.ChangeTime = item.OperatorTime;
    //        co.MallID = item.MallID;
    //        #region 核销方记录
    //        co.OperationType = verifiType;
    //        co.ShopID = item.OperatorShopID;
    //        #endregion
    //        coList.Add(co);
    //        #endregion
    //    }
    //    #endregion

    //    #region 将聚合好的数据保存在数据库中
    //    /// <summary>
    //    /// 将聚合好的数据保存在数据库中
    //    /// </summary>
    //    /// <param name="dailyDic">每日累计核销数量统计</param>
    //    /// <param name="totalDic">累计核销数量统计</param>
    //    /// <returns></returns>
    //    private async Task HandleCVI(Dictionary<string, VSDailyGroupModel> dailyDic, Dictionary<string, VSTotalGroupModel> totalDic)
    //    {
    //        foreach (var daily in dailyDic.Values)
    //        {
    //            await dvsV2Rep.Statistics(daily.MallID, daily.OperatorShopID, daily.CardVoucherRuleID, daily.CreateTimeCount, daily.SType, daily.Count, daily.OperatorTime);
    //        }

    //        foreach (var total in totalDic.Values)
    //        {
    //            await tvsV2Rep.Statistics(total.MallID, total.OperatorShopID, total.CardVoucherRuleID, total.SType, total.Count);
    //        }
    //    }
    //    #endregion

    //    #region 在内存中聚合核销统计数量（每日/累计）
    //    /// <summary>
    //    /// 在内存中聚合核销统计数量（每日/累计）
    //    /// </summary>
    //    /// <param name="item"></param>
    //    /// <param name="dailyDic"></param>
    //    /// <param name="totalDic"></param>
    //    private void VSGroupHandle(CardVoucherInfo item, Dictionary<string, VSDailyGroupModel> dailyDic, Dictionary<string, VSTotalGroupModel> totalDic)
    //    {
    //        var verifyType = CouponBusiness.GetOperaType(item.Verification);
    //        long createTimeCount = Mc.Util.TimeHelper.GetAppointDaysNumber(item.OperatorTime);
    //        if (verifyType == Enum.OperationMethod.Mall) //商场统计
    //        {
    //            Enum.Basic.StatisticsType sType = Enum.Basic.StatisticsType.Mall;
    //            #region 每日核销统计
    //            //1. 商场每日 核销/撤销核销
    //            DailyDicGroup(item.MallID, 0, 0, createTimeCount, sType, item.OperatorTime, dailyDic);
    //            //2. 商场下的券模板每日 核销/撤销核销
    //            DailyDicGroup(item.MallID, 0, item.CardVoucherRuleID, createTimeCount, sType, item.OperatorTime, dailyDic);
    //            #endregion
    //            #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
    //            TotalDicGroup(item.MallID, 0, 0, sType, totalDic);
    //            TotalDicGroup(item.MallID, 0, item.CardVoucherRuleID, sType, totalDic);
    //            #endregion
    //        }
    //        else if (verifyType == Enum.OperationMethod.Shop && item.OperatorShopID > 0)   //商户统计
    //        {
    //            Enum.Basic.StatisticsType sType = Enum.Basic.StatisticsType.Shop;
    //            #region 每日核销统计
    //            //1. 商场下的商户每日 核销/撤销核销
    //            DailyDicGroup(item.MallID, item.OperatorShopID, 0, createTimeCount, sType, item.OperatorTime, dailyDic);
    //            //2. 商场下的商户下的券模板每日 核销/撤销核销
    //            DailyDicGroup(item.MallID, item.OperatorShopID, item.CardVoucherRuleID, createTimeCount, sType, item.OperatorTime, dailyDic);
    //            #endregion
    //            #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
    //            TotalDicGroup(item.MallID, item.OperatorShopID, 0, sType, totalDic);
    //            TotalDicGroup(item.MallID, item.OperatorShopID, item.CardVoucherRuleID, sType, totalDic);
    //            #endregion
    //        }
    //        Enum.Basic.StatisticsType sumType = Enum.Basic.StatisticsType.MallShopSum;
    //        #region 每日核销统计
    //        //1. 商场下的商户每日 核销/撤销核销
    //        DailyDicGroup(item.MallID, 0, 0, createTimeCount, sumType, item.OperatorTime, dailyDic);
    //        //2. 商场下的商户下的券模板每日 核销/撤销核销
    //        DailyDicGroup(item.MallID, 0, item.CardVoucherRuleID, createTimeCount, sumType, item.OperatorTime, dailyDic);
    //        #endregion
    //        #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
    //        TotalDicGroup(item.MallID, 0, 0, sumType, totalDic);
    //        TotalDicGroup(item.MallID, 0, item.CardVoucherRuleID, sumType, totalDic);
    //        #endregion
    //    }

    //    #region 每日累计核销数量
    //    private void DailyDicGroup(long mallID, long shopID, long cvrID, long createTimeCount, Enum.Basic.StatisticsType sType, DateTime createTime
    //        , Dictionary<string, VSDailyGroupModel> dailyDic)
    //    {
    //        string dailyKey = string.Format(keyFromat_Daily, mallID, shopID, cvrID, sType, createTimeCount);
    //        if (dailyDic.ContainsKey(dailyKey))
    //        {
    //            dailyDic[dailyKey].Count += 1;
    //        }
    //        else
    //        {
    //            dailyDic[dailyKey] = new VSDailyGroupModel()
    //            {
    //                Count = 1,
    //                CreateTimeCount = createTimeCount,
    //                CardVoucherRuleID = cvrID,
    //                MallID = mallID,
    //                OperatorShopID = shopID,
    //                SType = sType,
    //                OperatorTime = createTime
    //            };
    //        }
    //    }
    //    #endregion

    //    #region 总和累计核销数量
    //    private void TotalDicGroup(long mallID, long shopID, long cvrID, Enum.Basic.StatisticsType sType
    //        , Dictionary<string, VSTotalGroupModel> totalDic)
    //    {
    //        string totalKey = string.Format(keyFromat_Total, mallID, shopID, cvrID, sType);
    //        if (totalDic.ContainsKey(totalKey))
    //        {
    //            totalDic[totalKey].Count += 1;
    //        }
    //        else
    //        {
    //            totalDic[totalKey] = new VSTotalGroupModel()
    //            {
    //                Count = 1,
    //                CardVoucherRuleID = cvrID,
    //                MallID = mallID,
    //                OperatorShopID = shopID,
    //                SType = sType
    //            };
    //        }
    //    }
    //    #endregion
    //}
    //#endregion

    //#region 每日/累计 核销统计DTO
    //public class VSDailyGroupModel
    //{
    //    public long MallID { get; set; }

    //    public long OperatorShopID { get; set; }

    //    public long CardVoucherRuleID { get; set; }

    //    /// <summary>
    //    /// 券日期天
    //    /// </summary>
    //    public long CreateTimeCount { get; set; }

    //    /// <summary>
    //    /// 统计类别
    //    /// </summary>
    //    public Enum.Basic.StatisticsType SType { get; set; }

    //    /// <summary>
    //    /// 操作时间
    //    /// </summary>
    //    public DateTime OperatorTime { get; set; }

    //    /// <summary>
    //    /// 核销数量
    //    /// </summary>
    //    public int Count { get; set; }
    //}

    //public class VSTotalGroupModel
    //{
    //    public long MallID { get; set; }

    //    public long OperatorShopID { get; set; }

    //    public long CardVoucherRuleID { get; set; }

    //    /// <summary>
    //    /// 统计类别
    //    /// </summary>
    //    public Enum.Basic.StatisticsType SType { get; set; }

    //    /// <summary>
    //    /// 核销数量
    //    /// </summary>
    //    public int Count { get; set; }
    //}
    //#endregion
}
