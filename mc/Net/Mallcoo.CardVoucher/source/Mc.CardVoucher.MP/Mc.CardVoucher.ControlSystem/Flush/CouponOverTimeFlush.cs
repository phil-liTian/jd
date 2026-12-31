using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Enum;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    ///// <summary>
    ///// 刷掉券有效期有问题的所有券
    ///// </summary>
    //public class CouponOverTimeFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponOverTimeFlush> _lazy = new Lazy<CouponOverTimeFlush>(() => { return new CouponOverTimeFlush(); });
    //    public static CouponOverTimeFlush GetInstance
    //    {
    //        get { return _lazy.Value; }
    //    }
    //    private CouponOverTimeFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

    //    /// <summary>
    //    /// 卡券模板信息 - 异步仓储
    //    /// </summary>
    //    private static CardVoucherRuleRepositoryAsync CouponRuleRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
    //    #endregion

    //    Stopwatch sw = new Stopwatch();

    //    /// <summary>
    //    /// 文件路径
    //    /// </summary>
    //    private string FilePath = AppDomain.CurrentDomain.BaseDirectory;

    //    public async Task FlushOverTime()
    //    {
    //        var nowTime = DateTime.Now;
    //        FilePath = FilePath + "CouponOverTimeFlush" + nowTime.ToString("yyyyMMddHHmmss") + ".txt";
    //        RecordInLog("开始处理");

    //        Console.WriteLine("输入true后回车表示本次会处理数据（默认不处理）");
    //        string handle = Console.ReadLine();
    //        try
    //        {
    //            //先取出所有可能有问题的券
    //            sw.Restart();
    //            var allCouponList = await GetListByReceiveTime();
    //            if (allCouponList == null || allCouponList.Count == 0)
    //            {
    //                RecordInLog("未找到有问题的卡券");
    //                return;
    //            }

    //            //获取其对应的所有券模板信息
    //            var allRuleList = await GetListByCVRIDs(allCouponList.Select(x => x.CardVoucherRuleID).ToList());
    //            sw.Stop();
    //            RecordInLog("所有可能有问题的券及对应券模板已取出，券共 {0} 条，对应的券模板共 {1} 条，耗时 {2} 毫秒", allCouponList.Count, allRuleList.Count, sw.ElapsedMilliseconds);

    //            //将固定日期的券排除
    //            var cvrIDList = allRuleList.Select(x => x.ID).ToList();
    //            var second_CouponList = allCouponList.Where(x => cvrIDList.Contains(x.CardVoucherRuleID)).ToList();
    //            RecordInLog("已排除所有使用固定日期规则生成的券，还剩下 {0} 条", second_CouponList.Count);

    //            //最终需要处理的券信息集合记录
    //            List<CardVoucherInfo> need_CouponList = CheckCoupon(allRuleList, second_CouponList);

    //            //进行处理
    //            if (handle == "true")
    //            {
    //                await HandleCoupon(need_CouponList);
    //            }
    //            else
    //            {
    //                RecordInLog("本次不处理数据");
    //            }

    //            RecordInLog("恭喜，所有流程全部完成", second_CouponList.Count);
    //            RecordInLog("刷数据结果都写在文件“{0}”中，快去查看吧", FilePath);
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine(ex);
    //        }
    //    }

    //    #region 将有问题的券的有效期结束时间变更为正常
    //    /// <summary>
    //    /// 将有问题的券的有效期结束时间变更为正常
    //    /// </summary>
    //    /// <param name="couponList">需要处理的券集合</param>
    //    /// <returns></returns>
    //    private async Task HandleCoupon(List<CardVoucherInfo> couponList)
    //    {
    //        if (couponList == null || couponList.Count == 0)
    //        {
    //            RecordInLog("筛选后发现所有券都不需要处理");
    //            return;
    //        }

    //        //一条一条的修改
    //        foreach (var coupon in couponList)
    //        {
    //            var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.ID == coupon.ID);
    //            var update = CardVoucherInfoRepositoryAsync.Update.Set(x => x.OverdueTime, coupon.OverdueTime).Set(x => x.UpdateTime,DateTime.Now);
    //            await CouponRepAsync.UpdateOneAsync(filter: filter, update: update);
    //        }
    //    }
    //    #endregion

    //    #region 重新做券的有效期计算并比对，取出实际需要调整的券模板
    //    /// <summary>
    //    /// 重新做券的有效期计算并比对，取出实际需要调整的券模板
    //    /// </summary>
    //    /// <param name="cvrList">券模板集合</param>
    //    /// <param name="couponList">券集合</param>
    //    /// <returns></returns>
    //    private List<CardVoucherInfo> CheckCoupon(List<CardVoucherRule> cvrList, List<CardVoucherInfo> couponList)
    //    {
    //        //最终需要处理的券信息集合记录
    //        List<CardVoucherInfo> need_CouponList = new List<CardVoucherInfo>();

    //        #region 最终需要处理的券信息筛选
    //        //每张券都重新计算一遍有效期
    //        foreach (var coupon in couponList)
    //        {
    //            //有效期依据此基础时间进行计算
    //            var baseTime = coupon.ReceiveTime;
    //            //获取其对应的券模板
    //            var cvr = cvrList.FirstOrDefault(x => x.ID == coupon.CardVoucherRuleID);

    //            //注：为了兼容老数据，DelayEffectiveTime = 0 表示当天生效，EffectiveDays = 1 有效天数 1 天
    //            DateTime enableTime = baseTime.Date.AddDays(cvr.DelayEffectiveDays).Add(cvr.DelayEffectiveTime);
    //            DateTime overdueTime = baseTime.Date.AddDays((cvr.DelayEffectiveDays + cvr.EffectiveDays - 1)).Add(cvr.EffectiveTime);

    //            //如果开始时间相当，但是结束时间比当前计算的时间多了一天，则表示该券有问题，需要处理
    //            Console.WriteLine("券（{0}）本身有效期：{1} 至 {2}，重新计算的有效期：{3} 至 {4}，注：基础时间（{5}）", coupon.ID, coupon.EnableTime, coupon.OverdueTime, enableTime, overdueTime, baseTime);
    //            if (coupon.EnableTime == enableTime && coupon.OverdueTime.AddDays(-1) == overdueTime)
    //            {
    //                coupon.OverdueTime = overdueTime;
    //                need_CouponList.Add(coupon);
    //            }
    //        }
    //        #endregion

    //        #region 打印最终需要处理的券信息
    //        RecordInLog("最终需要修复的券数据共 {0} 条，列出如下", need_CouponList.Count);
    //        RecordInLog("CouponID   CVRID   MallID");
    //        foreach (var need_Coupon in need_CouponList)
    //        {
    //            RecordInLog("{0}   {1}   {2}", need_Coupon.ID, need_Coupon.CardVoucherRuleID, need_Coupon.MallID);
    //        }
    //        #endregion

    //        return need_CouponList;
    //    }
    //    #endregion

    //    #region 取出券对应的所有券模板ID
    //    /// <summary>
    //    /// 取出券对应的所有券模板ID
    //    /// </summary>
    //    /// <param name="cvrIDList">券模板ID集合</param>
    //    /// <returns></returns>
    //    private async Task<List<CardVoucherRule>> GetListByCVRIDs(List<long> cvrIDList)
    //    {
    //        var filter = CardVoucherRuleRepositoryAsync.Filter.Where(x => cvrIDList.Contains(x.ID) && !x.IsFixedDate);
    //        var projection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.MallID)
    //            .Include(x => x.DelayEffectiveDays).Include(x => x.DelayEffectiveTime).Include(x => x.EffectiveDays).Include(x => x.EffectiveTime);

    //        var cvrList = await CouponRuleRepAsync.GetListAsync(filter: filter, projection: projection);
    //        return cvrList;
    //    }
    //    #endregion

    //    #region 取出所有可能有问题的券
    //    /// <summary>
    //    /// 取出所有可能有问题的券
    //    /// </summary>
    //    /// <returns></returns>
    //    private async Task<List<CardVoucherInfo>> GetListByReceiveTime()
    //    {
    //        List<CardVoucherType> typeList = new List<CardVoucherType>() { CardVoucherType.Vouchers, CardVoucherType.DiscountCoupon, CardVoucherType.ExchangeVoucher, CardVoucherType.Coupon, CardVoucherType.ParkingTicket, CardVoucherType.BuyCoupons };
    //        var startTime = new DateTime(2019, 1, 7, 22, 38, 0);
    //        var endTime = new DateTime(2019, 1, 8, 9, 51, 0);
    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.ReceiveTime >= startTime && x.ReceiveTime <= endTime && typeList.Contains(x.Type));

    //        var projection = CardVoucherInfoRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.CardVoucherRuleID).Include(x => x.MallID)
    //            .Include(x => x.ReceiveTime).Include(x => x.EnableTime).Include(x => x.OverdueTime).Include(x => x.UseState);

    //        var couponList = await CouponRepAsync.GetListAsync(filter: filter, projection: projection, limit: 5000);
    //        return couponList;
    //    }
    //    #endregion

    //    #region 将消息写入文件，一行一条消息
    //    /// <summary>
    //    /// 将消息写入文件，一行一条消息
    //    /// </summary>
    //    /// <param name="IDList"></param>
    //    private void RecordInLog(string format, params object[] args)
    //    {
    //        string message = string.Format(format, args);
    //        List<string> messageList = new List<string>() { message };
    //        System.IO.File.AppendAllLines(FilePath, messageList);

    //        Console.WriteLine(message);
    //    }
    //    #endregion

    //    #region 将有效天数为 0 的券模板刷回来，把其值从 0 改为 1
    //    ///// <summary>
    //    ///// 将有效天数为 0 的券模板刷回来，把其值从 0 改为 1
    //    ///// </summary>
    //    ///// <returns></returns>
    //    //private async Task UpdateEffectiveDays()
    //    //{
    //    //    List<long> cvrIDList = new List<long>() { 86002, 86003, 86008, 86009 };
    //    //    var filter = CardVoucherRuleRepositoryAsync.Filter.Where(x => cvrIDList.Contains(x.ID) && !x.IsFixedDate && x.EffectiveDays == 0);
    //    //    var update = CardVoucherRuleRepositoryAsync.Update.Set(x => x.EffectiveDays, 1);
    //    //    await CouponRuleRepAsync.UpdateOneAsync(filter: filter, update: update);

    //    //    System.Threading.Thread.Sleep(2000);
    //    //}
    //    #endregion
    //}
}
