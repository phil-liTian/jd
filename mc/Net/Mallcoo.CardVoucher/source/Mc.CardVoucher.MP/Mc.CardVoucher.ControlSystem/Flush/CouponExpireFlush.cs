using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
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
    ///// 将所有未过期的卡券数据刷新到 卡券待过期任务表中
    ///// </summary>
    //public class CouponExpireFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponExpireFlush> _lazy = new Lazy<CouponExpireFlush>(() => { return new CouponExpireFlush(); });
    //    public static CouponExpireFlush GetInstance
    //    {
    //        get { return _lazy.Value; }
    //    }
    //    private CouponExpireFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

    //    /// <summary>
    //    /// 卡券过期任务表，将到了过期时间的卡券全部过期掉 - 异步仓储
    //    /// </summary>
    //    private static CouponExpireTaskRepository CouponExpireTaskRepAsync => RepositoryContainer.Resolve<CouponExpireTaskRepository>();
    //    #endregion

    //    Stopwatch sw = new Stopwatch();

    //    //private const int LIMIT = 1000;
    //    private const int LIMIT = 10000;
        
    //    #region 全量读取方式【废弃】
    //    //public async Task FlushExpire()
    //    //{
    //    //    var nowTime = DateTime.Now;

    //    //    #region 指定时间开始执行任务
    //    //    Console.WriteLine("请设置该程序的具体执行时间，例：{0}", nowTime.AddDays(1).ToString("yyyy-MM-dd 02:30:00"));
    //    //    DateTime invokeTime = DateTime.Parse(Console.ReadLine());
    //    //    if (invokeTime < nowTime)
    //    //    {
    //    //        Console.WriteLine("程序执行时间不能小于当前时间");
    //    //        return;
    //    //    }
    //    //    Console.WriteLine("程序将于 {0} 开始执行，请勿关闭此控制台", invokeTime.ToString("yyyy-MM-dd HH:mm:ss"));
    //    //    //线程需要休眠的时间
    //    //    int sleepMilli = Convert.ToInt32((invokeTime - nowTime).TotalMilliseconds);
    //    //    System.Threading.Thread.Sleep(sleepMilli);
    //    //    nowTime = DateTime.Now;
    //    //    #endregion

    //    //    try
    //    //    {
    //    //        Console.WriteLine("开始处理，具体执行流程请查看log日志");

    //    //        //TODO 先将过期任务表数据全部清除，然后再全量往里面刷数据
    //    //        await CouponExpireTaskRepAsync.DeleteManyAsync(x => x.ID >= 1);

    //    //        System.Threading.Thread.Sleep(3000);

    //    //        nowTime = DateTime.Now;

    //    //        var TotalCount = await CouponRepAsync.CountAsync(null);
    //    //        Mc.Log.Log4Helper.GetInstance.Info("需要处理的 CardVoucherInfo 表共有“{0}”条数据", TotalCount);

    //    //        //批量刷数据
    //    //        await FlushBatch();

    //    //        Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", (DateTime.Now - nowTime).TotalSeconds);
    //    //        Mc.Log.Log4Helper.GetInstance.Info("恭喜，数据处理完成，共耗时“{0}”秒", (DateTime.Now - nowTime).TotalSeconds);
    //    //    }
    //    //    catch (Exception ex)
    //    //    {
    //    //        Mc.Log.Log4Helper.GetInstance.Info(ex.ToString());
    //    //    }
    //    //}

    //    //List<State> stateList = new List<State>() { State.Freezed, State.Normal };
    //    //private async Task FlushBatch(long id = 0)
    //    //{
    //    //    var cviList = await CouponRepAsync.GetListByGtID(id, LIMIT);
    //    //    if (cviList == null || cviList.Count == 0)
    //    //    {
    //    //        Mc.Log.Log4Helper.GetInstance.Info("本批次已无数据，id：{0}", id);
    //    //        return;
    //    //    }
    //    //    Mc.Log.Log4Helper.GetInstance.Info("开始处理本批次数据，共“{0}”条，id：{1}", cviList.Count, id);

    //    //    #region 筛选并存入待过期任务表的卡券
    //    //    var cviOKList = cviList.Where(x => x.UseState == Enum.UseCouponState.Normal && x.ReceiveState == Enum.ReceiveState.Receive && stateList.Contains(x.State)).ToList();
    //    //    if (cviOKList == null || cviOKList.Count == 0)
    //    //    {
    //    //        Mc.Log.Log4Helper.GetInstance.Info("本批次没有需要存入待过期任务表的卡券");
    //    //    }
    //    //    else
    //    //    {
    //    //        Mc.Log.Log4Helper.GetInstance.Info("本批次符合要求的数据共“{0}”条", cviOKList.Count);
    //    //        //将指定卡券集合批量保存到 待过期任务表中
    //    //        await AddCouponExpire(cviOKList);
    //    //    }
    //    //    #endregion

    //    //    #region 开始执行下一批
    //    //    if (cviList.Count >= LIMIT)
    //    //    {
    //    //        var maxID = cviList.Max(x => x.ID);
    //    //        await FlushBatch(maxID);
    //    //    }
    //    //    #endregion
    //    //}
    //    #endregion
        
    //    /// <summary>
    //    /// 将待过期的卡券数据刷新到 卡券待过期任务表 中 - 全量
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task FlushExpire()
    //    {
    //        var nowTime = DateTime.Now;

    //        #region 指定时间开始执行任务
    //        Console.WriteLine("请设置该程序的具体执行时间，例：{0}", nowTime.AddDays(1).ToString("yyyy-MM-dd 03:30:00"));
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

    //        Console.WriteLine("开始处理");
    //        try
    //        {
    //            //TODO 先将过期任务表数据全部清除，然后再全量往里面刷数据
    //            await CouponExpireTaskRepAsync.DeleteManyAsync(x => x.ID >= 1);

    //            System.Threading.Thread.Sleep(3000);
                
    //            var mallIDList = await CouponRepAsync.GetAllMallID();
    //            if (mallIDList == null || mallIDList.Count == 0) { return; }

    //            //开始按批次获取数据（一次取一个mallID）
    //            for (int i = 0; i < mallIDList.Count; i++)
    //            {
    //                List<long> okMallIDList = new List<long>() { mallIDList[i] };
    //                await FlushBatch(0, okMallIDList, nowTime);
    //            }

    //            Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", (DateTime.Now - nowTime).TotalSeconds);
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine(ex);
    //        }
    //    }

    //    /// <summary>
    //    /// 递归批量刷新待过期的卡券到过期任务表中
    //    /// </summary>
    //    /// <param name="id">券当前批次的最大ID</param>
    //    /// <param name="mallIDList">商场ID集合</param>
    //    /// <param name="nowTime">当前时间</param>
    //    /// <returns></returns>
    //    private async Task FlushBatch(long id, List<long> mallIDList, DateTime nowTime)
    //    {
    //        Console.WriteLine("开始处理本批次数据，{0}", string.Join(",", mallIDList));
    //        sw.Restart();
    //        var cviList = await CouponRepAsync.GetNotExpired(id, nowTime, mallIDList, LIMIT);
    //        if (cviList == null || cviList.Count == 0)
    //        {
    //            Console.WriteLine("本批次已无数据，ID：{0}", id);
    //            return;
    //        }

    //        //将指定卡券集合批量保存到 待过期任务表中
    //        await AddCouponExpire(cviList);

    //        sw.Stop();
    //        Console.WriteLine("本批次共处理“{0}”条数据，耗时“{1}”毫秒", cviList.Count, sw.ElapsedMilliseconds);

    //        #region 开始执行下一批
    //        if (cviList.Count >= LIMIT)
    //        {
    //            var maxID = cviList.Max(x => x.ID);
    //            await FlushBatch(maxID, mallIDList, nowTime);
    //        }
    //        #endregion
    //    }

    //    #region 将指定卡券集合批量保存到 待过期任务表中
    //    /// <summary>
    //    /// 将指定卡券集合批量保存到 待过期任务表中
    //    /// </summary>
    //    /// <param name="cviList"></param>
    //    /// <returns></returns>
    //    private async Task AddCouponExpire(List<CardVoucherInfo> cviList)
    //    {
    //        List<CouponExpireTask> couponExpireTasks = new List<CouponExpireTask>();
    //        foreach (var cvi in cviList)
    //        {
    //            couponExpireTasks.Add(new CouponExpireTask()
    //            {
    //                MallID = cvi.MallID,
    //                CVIID = cvi.ID,
    //                OverdueTimeFormat = int.Parse(cvi.OverdueTime.ToString("yyyyMMdd")),
    //                OverdueTime = cvi.OverdueTime
    //            });
    //        }

    //        await CouponExpireTaskRepAsync.AddBatch(couponExpireTasks);
    //    }
    //    #endregion
    //}
}
