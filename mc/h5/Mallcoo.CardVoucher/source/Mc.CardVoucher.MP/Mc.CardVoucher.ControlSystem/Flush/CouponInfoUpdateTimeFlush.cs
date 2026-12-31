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

namespace Mc.CardVoucher.ControlSystem.Flush
{
    ///// <summary>
    ///// 处理券表新增的“更新时间”字段的默认值
    ///// </summary>
    //public class CouponInfoUpdateTimeFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponInfoUpdateTimeFlush> _lazy = new Lazy<CouponInfoUpdateTimeFlush>(() => { return new CouponInfoUpdateTimeFlush(); });
    //    public static CouponInfoUpdateTimeFlush GetInstance => _lazy.Value;
    //    private CouponInfoUpdateTimeFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
    //    #endregion

    //    //每页获取的数量
    //    private const int LIMIT = 20000;

    //    Stopwatch sw = new Stopwatch();

    //    public async Task FlushUpdateTime()
    //    {
    //        DateTime nowTime = DateTime.Now;

    //        #region 指定时间开始执行任务
    //        Console.WriteLine("请设置该程序的具体执行时间，例：{0}", nowTime.AddDays(1).ToString("yyyy-MM-dd 03:30:00"));
    //        DateTime invokeTime = DateTime.Parse(Console.ReadLine());
    //        Console.WriteLine("程序将于 {0} 开始执行，请勿关闭此控制台", invokeTime.ToString("yyyy-MM-dd HH:mm:ss"));
    //        //线程需要休眠的时间
    //        int sleepMilli = Convert.ToInt32((invokeTime - nowTime).TotalMilliseconds);
    //        System.Threading.Thread.Sleep(sleepMilli);
    //        nowTime = DateTime.Now;
    //        #endregion

    //        Console.WriteLine("开始处理，预计耗时 数 小时 ");
    //        sw.Restart();

    //        try
    //        {
    //            //刷新 
    //            await UpdateTimeHandle(50997516);

    //            sw.Stop();
    //            Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", ((double)sw.ElapsedMilliseconds / 1000));
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine(ex);
    //        }
    //    }

    //    /// <summary>
    //    /// 更新时间 处理
    //    /// </summary>
    //    /// <param name="maxID">当前处理批次数据的最大ID</param>
    //    /// <returns></returns>
    //    private async Task UpdateTimeHandle(long maxID)
    //    {
    //        #region 分页获取券数据
    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.ID > maxID);
    //        var projection = CardVoucherInfoRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.CreateTime).Include(x => x.UpdateTime);
    //        var sort = CardVoucherInfoRepositoryAsync.Sort.Ascending(x => x.ID);
    //        List<CardVoucherInfo> couponList = await CouponRepAsync.GetListAsync(filter: filter, projection: projection, sort: sort, limit: LIMIT);
    //        if (couponList == null || couponList.Count == 0)
    //        {
    //            Console.WriteLine("本批次没有找到对应数据");
    //            return;
    //        }
    //        #endregion

    //        DateTime nowTime = DateTime.Now;
    //        #region 处理券表 新增的 更新时间
    //        foreach (var coupon in couponList)
    //        {
    //            if (coupon.UpdateTime == coupon.CreateTime) { continue; }
    //            //当没有更新时间时，将券的创建时间变更为其更新时间
    //            await CouponRepAsync.UpdateOneAsync(x => x.ID == coupon.ID, u => u.Set(x => x.UpdateTime, coupon.CreateTime));
    //        }
    //        #endregion

    //        #region 开始下一批
    //        maxID = couponList.Max(x => x.ID);
    //        Console.WriteLine("本批次共“{0}”条数据处理完成，MaxID：{1}，开始处理下一批", LIMIT, maxID);
    //        await UpdateTimeHandle(maxID);
    //        #endregion
    //    }
    //}
}
