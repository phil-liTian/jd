using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Enum;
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
    ///// <summary>
    ///// 券批量作废（一般用于商场发错数据）
    ///// </summary>
    //public class CouponAbolishFlush
    //{
    //    #region GetInstance
    //    private static Lazy<CouponAbolishFlush> _lazy = new Lazy<CouponAbolishFlush>(() => { return new CouponAbolishFlush(); });
    //    public static CouponAbolishFlush GetInstance => _lazy.Value;
    //    private CouponAbolishFlush() { }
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
    //        Console.WriteLine("在使用此程序前，请先确认以下步骤是否完成（如果已完成，请直接回车）");
    //        Console.WriteLine("1. 有运营发错券的邮件，并已确认好风险");
    //        Console.WriteLine("2. 有给运维同事的刷数据邮件申请");
    //        Console.WriteLine("3. 有需要处理的券码的Excel文件（一行一个券码，券码标题：VCode）");
    //        Console.WriteLine("4. 不管券处于什么状态，都会被刷成“已作废”，请做好觉悟");
    //        Console.ReadLine();
    //        try
    //        {
    //            long mallID = GetMallID();

    //            #region 读取 excel 内容到 DataTable 中
    //            DataTable table = ExcelHelper.ReadExcel();
    //            sw.Restart();
    //            if (table == null || table.Rows.Count == 0)
    //            {
    //                Console.WriteLine("指定excel中未获取到内容，请检查后重试");
    //                return;
    //            }
    //            List<AbolishRequestModel> abolishList = Mc.CardVoucher.Entity.ModelConvertHelper<AbolishRequestModel>.ConvertToModel(table);
    //            if (abolishList == null || abolishList.Count == 0)
    //            {
    //                Console.WriteLine("抱歉，未获取到数据，请检查后重试");
    //                return;
    //            }
    //            Console.WriteLine("共有“{0}”条数据需要处理", abolishList.Count);
    //            #endregion

    //            //处理的数据条数记录
    //            int count = 0;
    //            foreach (var abolish in abolishList)
    //            {
    //                count++;
    //                await Abolish(mallID, abolish);

    //                if (count % 100 == 0 || count == abolishList.Count)
    //                {
    //                    Console.WriteLine("当前已处理：{0} 条数据", count);
    //                }
    //            }

    //            sw.Stop();
    //            Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", sw.Elapsed.Seconds);
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine(ex);
    //        }
    //    }

    //    /// <summary>
    //    /// 作废指定的一张券
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="abolishModel">需要作废券入参</param>
    //    /// <returns></returns>
    //    private async Task Abolish(long mallID, AbolishRequestModel abolishModel)
    //    {
    //        if (mallID <= 0 || abolishModel == null || string.IsNullOrWhiteSpace(abolishModel.VCode)) { return; }

    //        var filter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.MallID == mallID && x.VCode == abolishModel.VCode);
    //        var update = CardVoucherInfoRepositoryAsync.Update.Set(x => x.UseState, UseCouponState.GroupbuyCancel).Set(x => x.UpdateTime, DateTime.Now);

    //        await CouponRepAsync.UpdateOneAsync(filter: filter, update: update);
    //    }

    //    #region 获取MallID
    //    /// <summary>
    //    /// 获取MallID
    //    /// </summary>
    //    /// <returns></returns>
    //    private long GetMallID()
    //    {
    //        Console.WriteLine("请输入要处理数据商场的 MallID（输入后回车）");
    //        string mallIDStr = Console.ReadLine();
    //        long mallID = 0;
    //        if (!long.TryParse(mallIDStr, out mallID))
    //        {
    //            Console.WriteLine("MallID 输入错误，请重新输入");
    //            GetMallID();
    //        }
    //        return mallID;
    //    }
    //    #endregion
    //}

    //public class AbolishRequestModel
    //{
    //    /// <summary>
    //    /// 券码
    //    /// </summary>
    //    public string VCode { get; set; }
    //}
}
