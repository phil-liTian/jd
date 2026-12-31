using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    //public class CouponMergeReverseFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponMergeReverseFlush> _lazy = new Lazy<CouponMergeReverseFlush>(() => { return new CouponMergeReverseFlush(); });
    //    public static CouponMergeReverseFlush GetInstance => _lazy.Value;
    //    private CouponMergeReverseFlush() { }
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
    //    #endregion

    //    private Stopwatch sw = new Stopwatch();

    //    /// <summary>
    //    /// 日志文件
    //    /// </summary>
    //    private static readonly string FilePath = AppDomain.CurrentDomain.BaseDirectory + string.Format("mergeReverseFlush_{0}.txt", DateTime.Now.ToString("yyyyMMddHHmmss"));

    //    public async Task MergeRevrseFlush()
    //    {
    //        #region 读取 excel 内容到 DataTable 中
    //        DataTable table = ExcelHelper.ReadExcel();
    //        sw.Restart();
    //        if (table == null || table.Rows.Count == 0)
    //        {
    //            Console.WriteLine("指定excel中未获取到内容，请检查后重试");
    //            return;
    //        }
    //        List<MergeReverseModel> allMergeList = Mc.CardVoucher.Entity.ModelConvertHelper<MergeReverseModel>.ConvertToModel(table);
    //        #endregion

    //        #region 循环处理数据
    //        //第一行是增加券，第二行是减少券，以此类推
    //        List<MergeReverseModel> fromMergeList = new List<MergeReverseModel>(allMergeList.Count);
    //        List<MergeReverseModel> toMergeList = new List<MergeReverseModel>(allMergeList.Count);
    //        for (int i = 0; i < allMergeList.Count; i++)
    //        {
    //            toMergeList.Add(allMergeList[i]);
    //            i++;
    //            fromMergeList.Add(allMergeList[i]);
    //        }
    //        if (fromMergeList.Count == 0 || fromMergeList.Count != toMergeList.Count)
    //        {
    //            Console.WriteLine("数据条数错误，请检查");
    //            return;
    //        }
    //        #endregion

    //        //把之前增加的券，返回到减少的人身上
    //        for (int i = 0; i < fromMergeList.Count; i++)
    //        {
    //            MergeReverseModel fromMerge = fromMergeList[i];
    //            MergeReverseModel toMerge = toMergeList[i];

    //            //券反合并
    //            await CouponReverse(fromMerge, toMerge);
    //        }

    //        Log(string.Format("恭喜，流程完成，快去看日志吧，就存放在“{0}”中", FilePath));
    //    }

    //    private async Task CouponReverse(MergeReverseModel fromMerge, MergeReverseModel toMerge)
    //    {
    //        List<CardVoucherInfo> couponList = await CouponRepAsync.GetListAsync(x => x.MallID == fromMerge.MallID && x.UserID == fromMerge.UserID && x.OriginalUID == toMerge.UserID);
    //        if (couponList == null || couponList.Count == 0)
    //        {
    //            Log(string.Format("未找到对应券，fromUserID：{0}，toUserID：{1}", fromMerge.UserID, toMerge.UserID));
    //            return;
    //        }

    //        var couponIDs = couponList.Select(x => x.ID);
    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => couponIDs.Contains(x.ID));
    //        var update = CardVoucherInfoRepositoryAsync.Update.Set(x => x.UserID, toMerge.UserID).Set(x => x.OriginalUID, fromMerge.UserID);
    //        await CouponRepAsync.UpdateManyAsync(filter: filter, update: update);

    //        Log(string.Format("反合并成功，fromUserID：{0}，toUserID：{1}，券ID集合：{2}", fromMerge.UserID, toMerge.UserID, string.Join(",", couponIDs.ToArray())));
    //    }

    //    private void Log(string content)
    //    {
    //        Console.WriteLine(content);

    //        content = content + "\r\n";
    //        System.IO.File.AppendAllText(FilePath, content);
    //    }
    //}

    ///// <summary>
    ///// 反向合并Model
    ///// </summary>
    //public class MergeReverseModel
    //{
    //    /// <summary>
    //    /// 商场ID
    //    /// </summary>
    //    public long MallID { get; set; }

    //    /// <summary>
    //    /// 用户ID
    //    /// </summary>
    //    public long UserID { get; set; }

    //    /// <summary>
    //    /// 描述
    //    /// </summary>
    //    public string Desc { get; set; }
    //}
}
