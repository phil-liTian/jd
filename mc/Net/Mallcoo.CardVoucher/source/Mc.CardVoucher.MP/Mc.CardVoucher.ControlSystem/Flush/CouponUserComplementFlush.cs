using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    ///// <summary>
    ///// 将未补全好的卡券保存到 卡券待补全用户信息任务表 中
    ///// </summary>
    //public class CouponUserComplementFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponUserComplementFlush> _lazy = new Lazy<CouponUserComplementFlush>(() => { return new CouponUserComplementFlush(); });
    //    public static CouponUserComplementFlush GetInstance
    //    {
    //        get { return _lazy.Value; }
    //    }
    //    private CouponUserComplementFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

    //    /// <summary>
    //    /// 卡券待补全用户信息 - 异步仓储
    //    /// </summary>
    //    private CouponUserComplementTaskRepositoryAsync CouponUserComplementTaskRepAsync => RepositoryContainer.Resolve<CouponUserComplementTaskRepositoryAsync>();
    //    #endregion

    //    /// <summary>
    //    /// 每批次获取的数据量
    //    /// </summary>
    //    private const int LIMIT = 1000;

    //    private static long maxCouponID = 0;

    //    Stopwatch sw = new Stopwatch();

    //    /// <summary>
    //    /// 全量刷新待补全用户的卡券数据到任务表中
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task FlushUserComplement()
    //    {
    //        var nowTime = DateTime.Now;

    //        #region 指定时间开始执行任务
    //        Console.WriteLine("请设置该程序的具体执行时间，例：{0}", nowTime.AddDays(1).ToString("yyyy-MM-dd 02:30:00"));
    //        DateTime invokeTime = DateTime.Parse(Console.ReadLine());
    //        if (invokeTime < nowTime)
    //        {
    //            Console.WriteLine("程序执行时间不能小于当前时间");
    //            return;
    //        }
    //        Console.WriteLine("程序将于 {0} 开始执行，请勿关闭此控制台", invokeTime.ToString("yyyy-MM-dd HH:mm:ss"));
    //        //线程需要休眠的时间
    //        int sleepMilli = Convert.ToInt32((invokeTime - nowTime).TotalMilliseconds);
    //        System.Threading.Thread.Sleep(sleepMilli);
    //        nowTime = DateTime.Now;
    //        #endregion

    //        var mallIDList = await CouponRepAsync.GetAllMallID();
    //        if (mallIDList == null || mallIDList.Count == 0) { return; }

    //        //开始按批次获取数据（一次取两个mallID）
    //        List<long> okMallIDList = new List<long>();
    //        for (int i = 0; i < mallIDList.Count; i++)
    //        {
    //            okMallIDList.Add(mallIDList[i]);
    //            if (okMallIDList.Count == 2 || i == (mallIDList.Count - 1))
    //            {
    //                await FlushBatch(okMallIDList, nowTime);
    //                okMallIDList.Clear();
    //            }
    //        }

    //        Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", (DateTime.Now - nowTime).Seconds);
    //    }

    //    private async Task FlushBatch(List<long> mallIDList, DateTime nowTime)
    //    {
    //        Console.WriteLine("开始处理本批次数据");
    //        sw.Restart();

    //        var filterForCVI = CardVoucherInfoRepositoryAsync.Filter.Or(
    //                    CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.CardNo), ""),
    //                    CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.Mobile), ""),
    //                    CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.NickName), ""),
    //                    CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.CardNo), MongoDB.Bson.BsonNull.Value),
    //                    CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.Mobile), MongoDB.Bson.BsonNull.Value),
    //                    CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.NickName), MongoDB.Bson.BsonNull.Value)
    //                    );
    //        filterForCVI = CardVoucherInfoRepositoryAsync.Filter.And(filterForCVI, CardVoucherInfoRepositoryAsync.Filter.In(nameof(CardVoucherInfo.MallID), mallIDList)
    //            , CardVoucherInfoRepositoryAsync.Filter.Gt(nameof(CardVoucherInfo.ID), maxCouponID));

    //        var projectionForCVI = CardVoucherInfoRepositoryAsync.Projection.Include(nameof(CardVoucherInfo.UserID))
    //                .Include(nameof(CardVoucherInfo.MallID)).Include(nameof(CardVoucherInfo.ID));

    //        var couponList = await CouponRepAsync.GetListAsync(filter: filterForCVI, projection: projectionForCVI, limit: LIMIT);
    //        if (couponList == null || couponList.Count == 0)
    //        {
    //            Console.WriteLine("本批次已无数据");
    //            return;
    //        }

    //        //批量将待补全的卡券信息保存到任务表中
    //        await AddBatchCUCTask(couponList);

    //        sw.Stop();
    //        Console.WriteLine("本批次共处理“{0}”条数据，耗时“{1}”毫秒", couponList.Count, sw.ElapsedMilliseconds);

    //        #region 开始执行下一批
    //        if (couponList.Count >= LIMIT)
    //        {
    //            maxCouponID = couponList.Max(x => x.ID);
    //            await FlushBatch(mallIDList, nowTime);
    //        }
    //        #endregion
    //    }

    //    #region 批量将待补全的卡券信息保存到任务表中
    //    /// <summary>
    //    /// 批量将待补全的卡券信息保存到任务表中
    //    /// </summary>
    //    /// <param name="couponList">卡券实体集合</param>
    //    /// <returns></returns>
    //    private async Task AddBatchCUCTask(List<CardVoucherInfo> couponList)
    //    {
    //        List<CouponUserComplementTask> couponUserComplementTasks = new List<CouponUserComplementTask>();
    //        foreach (var coupon in couponList)
    //        {
    //            couponUserComplementTasks.Add(new CouponUserComplementTask()
    //            {
    //                MallID = coupon.MallID,
    //                CVIID = coupon.ID
    //            });
    //        }

    //        await CouponUserComplementTaskRepAsync.AddBatch(couponUserComplementTasks);
    //    }
    //    #endregion
    //}
}
