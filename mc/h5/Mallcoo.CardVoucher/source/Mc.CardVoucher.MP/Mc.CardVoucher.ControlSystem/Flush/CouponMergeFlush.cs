using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.ControlSystem.Util;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    ///// <summary>
    ///// 用户合并
    ///// </summary>
    //public class CouponMergeFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponMergeFlush> _lazy = new Lazy<CouponMergeFlush>(() => { return new CouponMergeFlush(); });
    //    public static CouponMergeFlush GetInstance => _lazy.Value;
    //    private CouponMergeFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
    //    #endregion

    //    private Stopwatch sw = new Stopwatch();
        
    //    public async Task Flush()
    //    {
    //        DateTime nowTime = DateTime.Now;

    //        Console.WriteLine("开始处理，预计耗时 1 分钟");

    //        try
    //        {
    //            #region 读取 excel 内容到 DataTable 中
    //            DataTable table = ExcelHelper.ReadExcel();
    //            sw.Restart();
    //            if (table == null || table.Rows.Count == 0)
    //            {
    //                Console.WriteLine("指定excel中未获取到内容，请检查后重试");
    //                return;
    //            }
    //            List<MergeModel> mergeList = Mc.CardVoucher.Entity.ModelConvertHelper<MergeModel>.ConvertToModel(table);
    //            #endregion

    //            #region 做数据库中合并用户操作
    //            //数据条数记录
    //            int count = 0;
    //            foreach (var merge in mergeList)
    //            {
    //                count++;
    //                await UserMerge(merge);

    //                if (count % 100 == 0 || count == mergeList.Count)
    //                {
    //                    Console.WriteLine("当前已处理：{0} 条数据", count);
    //                }
    //            }
    //            #endregion

    //            sw.Stop();
    //            Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", sw.Elapsed.Seconds);
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine(ex);
    //        }
    //    }

    //    #region 数据库合并用户
    //    /// <summary>
    //    /// 数据库合并用户
    //    /// </summary>
    //    /// <param name="merge">合并Model</param>
    //    /// <returns></returns>
    //    private async Task UserMerge(MergeModel merge)
    //    {
    //        if (merge.MallID <= 0 || merge.From_UID <= 0 || merge.To_UID <= 0) { return; }

    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.MallID == merge.MallID && x.UserID == merge.From_UID);
    //        var update = CardVoucherInfoRepositoryAsync.Update.Set(x => x.UserID, merge.To_UID).Set(x => x.OriginalUID, merge.From_UID);

    //        await CouponRepAsync.UpdateManyAsync(filter: filter, update: update);
    //    }
    //    #endregion
    //}

    //#region 合并实体
    //public class MergeModel
    //{
    //    /// <summary>
    //    /// 商场ID
    //    /// </summary>
    //    public long MallID { get; set; }

    //    /// <summary>
    //    /// 需要合并的用户ID
    //    /// </summary>
    //    public long From_UID { get; set; }

    //    /// <summary>
    //    /// 需要合并到的用户ID
    //    /// </summary>
    //    public long To_UID { get; set; }
    //}
    //#endregion
}
