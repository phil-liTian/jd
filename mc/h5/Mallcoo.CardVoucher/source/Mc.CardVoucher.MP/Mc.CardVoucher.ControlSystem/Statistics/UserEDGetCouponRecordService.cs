//using Mc.CardVoucher.Entity;
//using Mc.CardVoucher.MP.Repository;
//using Mc.CardVoucher.MP.Repository.Info;
//using MongoDB.Bson;
//using MongoDB.Repository;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Statistics
{
    ///// <summary>
    ///// 每人每日领取限制表处理
    ///// </summary>
    //public class UserEDGetCouponRecordService
    //{
    //    #region GetInstance
    //    private static Lazy<UserEDGetCouponRecordService> _lazy = new Lazy<UserEDGetCouponRecordService>(() => { return new UserEDGetCouponRecordService(); });
    //    public static UserEDGetCouponRecordService GetInstance
    //    {
    //        get { return _lazy.Value; }
    //    }
    //    private UserEDGetCouponRecordService() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 每人每日领取限制-异步仓储
    //    /// </summary>
    //    private UserEDGetCouponRecordRepository ugEDGetRep = RepositoryContainer.Resolve<UserEDGetCouponRecordRepository>();
    //    #endregion

    //    Stopwatch sw = new Stopwatch();

    //    /// <summary>
    //    /// 去掉重复的数据
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task Distinct()
    //    {
    //        DateTime nowTime = DateTime.Now;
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

    //        sw.Start();
    //        Console.WriteLine("开始刷新数据");
    //        var mallRawResult = await ugEDGetRep.DistinctAsync<long>(x => x.MallID, null);
    //        if (mallRawResult == null || mallRawResult.Count == 0)
    //        {
    //            Console.WriteLine("抱歉，当前未找到需要处理的MallID");
    //            return;
    //        }
    //        //根据MallID来聚合（不然数据太大了，一次性聚合会报错）
    //        foreach (var mallID in mallRawResult)
    //        {
    //            await AggregateByMallID(mallID);
    //        }
    //        sw.Stop();
    //        Console.WriteLine("所有数据处理完成，共耗时“{0}”毫秒", sw.ElapsedMilliseconds);
    //    }

    //    /// <summary>
    //    /// 根据MallID聚合数据
    //    /// </summary>
    //    /// <param name="mallID"></param>
    //    /// <returns></returns>
    //    private async Task AggregateByMallID(long mallID)
    //    {
    //        Console.WriteLine("````````````````````````````````````````````````");
    //        Console.WriteLine("开始聚合{0}的数据", mallID);
    //        List<Distinct> result = null;

    //        #region 聚合
    //        BsonDocument id = new BsonDocument
    //        {
    //            new BsonElement(nameof(UserEDGetCouponRecord.MallID), "$" + nameof(UserEDGetCouponRecord.MallID)),
    //            new BsonElement(nameof(UserEDGetCouponRecord.PICMID), "$" + nameof(UserEDGetCouponRecord.PICMID)),
    //            new BsonElement(nameof(UserEDGetCouponRecord.UID), "$" + nameof(UserEDGetCouponRecord.UID)),
    //            new BsonElement(nameof(UserEDGetCouponRecord.GetTimeCount),"$" + nameof(UserEDGetCouponRecord.GetTimeCount))
    //        };
    //        var rawResult = await ugEDGetRep.AggregateAsync<DistinctBD, BsonDocument>(x => x.MallID == mallID, u => id,
    //            (g) => new DistinctBD() { Value = g.Key, Count = g.Count() });
    //        if (rawResult == null || rawResult.Count == 0)
    //        {
    //            Console.WriteLine("抱歉，当前根据“{0}”未聚合到数据", mallID);
    //            return;
    //        }
    //        result = rawResult.Select(x => new Distinct()
    //        {
    //            MallID = x.Value.GetElement(nameof(UserEDGetCouponRecord.MallID)).Value.AsInt64,
    //            PICMID = x.Value.GetElement(nameof(UserEDGetCouponRecord.PICMID)).Value.AsInt64,
    //            UID = x.Value.GetElement(nameof(UserEDGetCouponRecord.UID)).Value.AsInt64,
    //            GetTimeCount = x.Value.GetElement(nameof(UserEDGetCouponRecord.GetTimeCount)).Value.AsInt64,
    //            Count = x.Count
    //        }).ToList();
    //        #endregion

    //        if (result == null || result.Count == 0)
    //        {
    //            Console.WriteLine("恭喜，当前没有聚合到重复数据");
    //            return;
    //        }
    //        var okResult = result.Where(x => x.Count > 1);
    //        if (okResult == null || okResult.Count() == 0)
    //        {
    //            Console.WriteLine("MallID:{0}，没有需要处理的重复数据", mallID);
    //            return;
    //        }
    //        Console.WriteLine("MallID:{0}，共有 {1} 条重复数据需要处理", mallID, okResult.Count());
    //        //处理重复数据
    //        foreach (var item in okResult)
    //        {
    //            var list = await ugEDGetRep.GetListAsync(x => x.MallID == item.MallID && x.PICMID == item.PICMID && x.UID == item.UID);
    //            if (list == null || list.Count <= 1) { continue; }

    //            list = list.OrderByDescending(x => x.Count).ToList();
    //            //将第二行及以后的count加起来，加到第一行的count中，当作总的count，然后将第二行及以后的数据都删除
    //            int sumCount = 0;
    //            List<string> ids = new List<string>();
    //            for (int i = 1; i < list.Count; i++)
    //            {
    //                sumCount += list[i].Count;
    //                ids.Add(list[i].ID);
    //            }
    //            await ugEDGetRep.DeleteManyAsync(x => ids.Contains(x.ID));
    //            await ugEDGetRep.UpdateOneAsync(x => x.ID == list[0].ID, u => u.Inc(f => f.Count, sumCount));
    //        }
    //        Console.WriteLine("MallID:{0} 数据处理完成", mallID);
    //    }
    //}
    //#region 重复值实体
    //public class DistinctBD
    //{
    //    public BsonDocument Value { get; set; }
    //    public int Count { get; set; }
    //}

    //public class Distinct : DistinctBD
    //{
    //    public long UID { get; set; }
    //    public long PICMID { get; set; }
    //    public long MallID { get; set; }
    //    public long GetTimeCount { get; set; }
    //}
    //#endregion
}
