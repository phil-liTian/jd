using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    ///// <summary>
    ///// 刷新微信券的领取时间（刚上线时发的微信券都没有领取时间）
    ///// </summary>
    //public class CouponWxReceiveTimeFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponWxReceiveTimeFlush> _lazy = new Lazy<CouponWxReceiveTimeFlush>(() => { return new CouponWxReceiveTimeFlush(); });
    //    public static CouponWxReceiveTimeFlush GetInstance
    //    {
    //        get { return _lazy.Value; }
    //    }
    //    private CouponWxReceiveTimeFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

    //    /// <summary>
    //    /// 券中心的券模板表 - 异步实例
    //    /// </summary>
    //    private CouponRuleRepositoryAsync CCCouponRuleRepAsync => RepositoryContainer.Resolve<CouponRuleRepositoryAsync>();
    //    #endregion

    //    /// <summary>
    //    /// 每批次获取的数据量
    //    /// </summary>
    //    private const int LIMIT = 1000;

    //    /// <summary>
    //    /// 总共处理的数据条数
    //    /// </summary>
    //    private int SumCount = 0;

    //    /// <summary>
    //    /// 记录ID的文件名
    //    /// </summary>
    //    private string IDFileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "CouponWxReceiveTimeFlush" + ".txt";
    //    /// <summary>
    //    /// 记录ID的文件路径
    //    /// </summary>
    //    private string IDFilePath = AppDomain.CurrentDomain.BaseDirectory;


    //    /// <summary>
    //    /// 微信券的平台类别值
    //    /// </summary>
    //    private const int WXPlatformType = 3;

    //    /// <summary>
    //    /// 刷新所有已领取但没有领取时间的数据
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task Flush()
    //    {
    //        Console.WriteLine("开始处理数据");

    //        IDFilePath += IDFileName;

    //        List<CouponRule> ccRuleList = await CCCouponRuleRepAsync.GetListAsync(x => x.PlatformType == WXPlatformType);
    //        Console.WriteLine("共获取到ccRuleList数据：{0} 条", ccRuleList.Count);
    //        IEnumerable<long> ccRuleIDs = ccRuleList.Select(x => x.PlatformID);
    //        Console.WriteLine("券模板ID列表：{0}", string.Join("、", ccRuleIDs));

    //        await FlushReceiveTime(ccRuleIDs);

    //        Console.WriteLine("写入的文件目录：{0}", IDFilePath);
    //        Console.WriteLine("恭喜，流程完成，共刷新数据“{0}”条", SumCount);
    //    }

    //    /// <summary>
    //    /// 刷新所有已领取但没有领取时间的数据（微信券）
    //    /// </summary>
    //    /// <returns></returns>
    //    private async Task FlushReceiveTime(IEnumerable<long> cvrIDs)
    //    {
    //        #region 分批次获取券数据
    //        var projection = CardVoucherInfoRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.ReceiveTime).Include(x => x.CreateTime);
    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.CardVoucherRuleID) && x.PlatformType == WXPlatformType);
    //        var cviList = await CouponRepAsync.GetListAsync(filter: filter, projection: projection);
    //        Console.WriteLine("获取到的券表数据是：{0}条", cviList.Count);
    //        if (cviList.Count == 0) { return; }
    //        #endregion

    //        #region 拼接及处理券数据
    //        List<string> IDList = new List<string>();
    //        foreach (var cvi in cviList)
    //        {
    //            await CouponRepAsync.UpdateOneAsync(x => x.ID == cvi.ID, CardVoucherInfoRepositoryAsync.Update.Set(x => x.ReceiveTime, cvi.CreateTime).Set(x => x.UpdateTime, DateTime.Now));

    //            IDList.Add(cvi.ID.ToString());

    //            SumCount++;
    //        }
    //        RecordIDInFile(IDList);
    //        #endregion
    //    }


    //    /// <summary>
    //    /// 将ID写入文件，一行一个ID
    //    /// </summary>
    //    /// <param name="IDList"></param>
    //    private void RecordIDInFile(List<string> IDList)
    //    {
    //        System.IO.File.WriteAllLines(IDFilePath, IDList);
    //    }
    //}
}
