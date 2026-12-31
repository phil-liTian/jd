using Mc.CardVoucher.ControlSystem.Repository;
using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Entity;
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

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 将指定时间内核销又撤销核销过的券明细数据导出到excel表格
    /// </summary>
    //public class CouponUseFouCancelUseExportExcel
    //{
    //    #region GetInstance
    //    private static Lazy<CouponUseFouCancelUseExportExcel> lazy = new Lazy<CouponUseFouCancelUseExportExcel>(() => { return new CouponUseFouCancelUseExportExcel(); });
    //    private CouponUseFouCancelUseExportExcel() { }

    //    public static CouponUseFouCancelUseExportExcel GetInstance => lazy.Value;
    //    #endregion

    //    #region Init
    //    /// <summary>
    //    /// 投放渠道表异步仓储
    //    /// </summary>
    //    private PutInChannelRepositoryAsync picRepo = RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();

    //    /// <summary>
    //    /// 券es - 异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync_ES couponRepEs = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync_ES>();

    //    /// <summary>
    //    /// 券生命周期表 - es仓储
    //    /// </summary>
    //    private CouponLifeCycle_ESRepository couponLifeRepEs = RepositoryContainer.Resolve<CouponLifeCycle_ESRepository>();

    //    /// <summary>
    //    /// 猫酷券模板异步仓储
    //    /// </summary>
    //    private Repository.CardVoucherRuleRepositoryAsync couponRuleRepo = RepositoryContainer.Resolve<Repository.CardVoucherRuleRepositoryAsync>();
    //    #endregion

    //    /// <summary>
    //    /// 每批次获取的券数量
    //    /// </summary>
    //    private int COUPON_LIMIT = 1000;

    //    public async Task Export()
    //    {
    //        Console.WriteLine("请输入要导出的数据类型，1：表1，2：表2，3：表1变更明细，4：表2变更明细");
    //        var opt = Console.ReadLine();
    //        int optInt = 0;
    //        if (!int.TryParse(opt, out optInt) || (optInt != 1 && optInt != 2 && optInt != 3 && optInt != 4))
    //        {
    //            Console.WriteLine("请输入有效数字");
    //            return;
    //        }

    //        long mallID = 12676;
    //        DateTime operatorTimeBegin = new DateTime(2025, 1, 23, 0, 0, 0);
    //        DateTime operatorTimeEnd = new DateTime(2025, 2, 17, 23, 59, 59);
    //        if (optInt == 1 || optInt == 3)
    //        {
    //            mallID = 12676;
    //            operatorTimeBegin = new DateTime(2025, 1, 23, 0, 0, 0);
    //            operatorTimeEnd = new DateTime(2025, 2, 17, 23, 59, 59);
    //        }
    //        else if (optInt == 2 || optInt == 4)
    //        {
    //            mallID = 12676;
    //            operatorTimeBegin = new DateTime(2025, 1, 23, 0, 0, 0);
    //            operatorTimeEnd = new DateTime(2025, 2, 17, 23, 59, 59);
    //        }

    //        long maxID = 0;



    //        ConsoleHelper.Log("开始导出数据，如果数据有问题会记录在当前目录的log日志文件中，执行完成可进去查看");
    //        string tempPath = AppDomain.CurrentDomain.BaseDirectory + "Export/";
    //        //DataTable table = CreateTable();
    //        DataTable table = CreateCouponLifeTable();
    //        List<PutInChannel> picList = await picRepo.GetAllList();

    //        var watch = Stopwatch.StartNew();
    //        int sumCount = 0;
    //        int filterSumCount = 0;
    //        ConsoleHelper.Log("开始查询并处理数据");
    //        for (int i = 0; i < 10000; i++)
    //        {
    //            ConsoleHelper.Log("开始处理 第 {0} 页数据", i + 1);

    //            Tuple<long, List<CardVoucherInfo>> couponTup = await couponRepEs.GetListForConsoleExport(mallID, operatorTimeBegin, operatorTimeEnd, maxID, COUPON_LIMIT);
    //            ConsoleHelper.Log("本次获取 couponList 共获取到 {0} 条数据", couponTup.Item2.Count);
    //            if (couponTup.Item2.Count == 0)
    //            {
    //                break;
    //            }
    //            List<CardVoucherInfo> couponList = couponTup.Item2;
    //            maxID = couponList.Max(x => x.ID);
    //            sumCount += couponList.Count;

    //            //从中筛选出撤销核销过的券
    //            //List<CardVoucherInfo> newCouponList = await FilterByCancelUse(couponList);
    //            var coupon_lifeTup = await FilterByCancelUseReturnLife(couponList);
    //            ConsoleHelper.Log("过滤后，还剩下 {0} 条数据需要处理", coupon_lifeTup.Item1.Count);
    //            if (coupon_lifeTup.Item1.Count == 0)
    //            {
    //                ConsoleHelper.Log("本次过滤后无任何数据需要处理");
    //                continue;
    //            }
    //            filterSumCount += coupon_lifeTup.Item1.Count;

    //            //处理当前批次数据（项目第二次需求，需要导出 CardVoucherInfo 对应的 CouponLifeCycle 数据）
    //            //await HandleCouponList(newCouponList, picList, table);
    //            //处理当前批次的 CouponLifeCycle数据
    //            await HandleCouponLifeList(coupon_lifeTup.Item2, couponList, table);

    //            //Table导出
    //            table = TableExport(table, tempPath, 50000);
    //        }
    //        ConsoleHelper.Log("数据查询并处理完成，本次共查询到 {0} 条数据，过滤后共剩下 {1} 条数据", sumCount, filterSumCount);
    //        //Table导出
    //        table = TableExport(table, tempPath, 0);

    //        watch.Stop();
    //        ConsoleHelper.Log("恭喜，全部导出完成，导出文件就存放在当前目录的“{0}”中，共耗时 {1} 秒", tempPath, watch.Elapsed.TotalSeconds);
    //    }

    //    /// <summary>
    //    /// 数据过滤并返回对应的生命周期集合
    //    /// </summary>
    //    /// <param name="couponList"></param>
    //    /// <returns></returns>
    //    private async Task<Tuple<List<CardVoucherInfo>, List<CouponLifeCycle>>> FilterByCancelUseReturnLife(List<CardVoucherInfo> couponList)
    //    {
    //        List<CardVoucherInfo> newCouponList = new List<CardVoucherInfo>(couponList.Count);
    //        List<CouponLifeCycle> newCouponLifeList = new List<CouponLifeCycle>();

    //        List<long> couponIDList = couponList.Select(x => x.ID).ToList();
    //        List<CouponLifeCycle> couponLifeList = await couponLifeRepEs.GetListByCouponIds(couponIDList);
    //        ConsoleHelper.Log("券生命周期获取完成，本次共获取到 {0} 条数据", couponLifeList.Count);

    //        foreach (CardVoucherInfo couponInfo in couponList)
    //        {
    //            CouponLifeCycle couponLife = couponLifeList.FirstOrDefault(x => x.CardVoucherInfoID == couponInfo.ID && x.ChangeType == CouponChangeType.CancelVerification);
    //            if (couponLife != null)
    //            {
    //                newCouponList.Add(couponInfo);
    //                newCouponLifeList.AddRange(couponLifeList.Where(x => x.CardVoucherInfoID == couponInfo.ID));
    //            }
    //        }

    //        return new Tuple<List<CardVoucherInfo>, List<CouponLifeCycle>>(newCouponList, newCouponLifeList);
    //    }


    //    /// <summary>
    //    /// 导出到excel中
    //    /// </summary>
    //    /// <param name="tempPath"></param>
    //    /// <param name="table"></param>
    //    /// <returns></returns>
    //    private void ExportExcel(string tempPath, DataTable table)
    //    {
    //        //Excel文件名称
    //        string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
    //        try
    //        {
    //            //导出Excel
    //            Mc.CardVoucher.Entity.Util.ExportExcel(table, tempPath, fileName);
    //        }
    //        catch (Exception ex)
    //        {
    //            ConsoleHelper.Log("导出Excel报错，错误信息：{0}", ex.ToString());
    //        }
    //    }

    //    /// <summary>
    //    /// Table导出
    //    /// </summary>
    //    /// <param name="table"></param>
    //    /// <param name="tempPath"></param>
    //    /// <param name="maxCount"></param>
    //    /// <returns></returns>
    //    private DataTable TableExport(DataTable table, string tempPath, int maxCount)
    //    {
    //        if (table.Rows.Count == 0 || table.Rows.Count < maxCount)
    //        {
    //            return table;
    //        }

    //        //导出excel
    //        ExportExcel(tempPath, table);
    //        //导出后重置table
    //        //return CreateTable();
    //        return CreateCouponLifeTable();
    //    }

    //    /// <summary>
    //    /// 处理本批次券数据
    //    /// </summary>
    //    /// <param name="couponList"></param>
    //    /// <param name="picList"></param>
    //    /// <param name="table"></param>
    //    /// <returns></returns>
    //    private async Task HandleCouponList(List<CardVoucherInfo> couponList, List<PutInChannel> picList, DataTable table)
    //    {
    //        IEnumerable<long> ruleIDs = couponList.Select(x => x.CardVoucherRuleID);
    //        List<CardVoucherRule> ruleList = await couponRuleRepo.GetListByIds(ruleIDs);
    //        ConsoleHelper.Log("本次获取 ruleList 共获取到 {0} 条数据", ruleList.Count);

    //        //生成DataTable
    //        foreach (CardVoucherInfo coupon in couponList)
    //        {
    //            CardVoucherRule rule = ruleList.FirstOrDefault(x => x.ID == coupon.CardVoucherRuleID);
    //            PutInChannel pic = picList.FirstOrDefault(x => x.ID == coupon.PutInChannelID);
    //            if (rule == null || pic == null)
    //            {
    //                ConsoleHelper.Log("未获取到券对应的券模板或者渠道，券ID：{0}，券码：{1}", coupon.ID, coupon.VCode);
    //                continue;
    //            }

    //            DataRow row = table.NewRow();
    //            row["券ID"] = coupon.ID;
    //            row["券码"] = coupon.VCode;
    //            row["商场券模板编号"] = rule.RuleNo;
    //            row["券名称"] = coupon.Name;
    //            row["券类型"] = coupon.Type.Description();
    //            row["有效期开始时间"] = coupon.EnableTime.ToString("yyyy-MM-dd HH:mm:ss");
    //            row["有效期结束时间"] = coupon.OverdueTime.ToString("yyyy-MM-dd HH:mm:ss");
    //            row["用户UID"] = coupon.UserID;
    //            row["会员手机号"] = coupon.Mobile;
    //            row["发券时间"] = coupon.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
    //            row["发券业务ID"] = coupon.ThirdPartyID;
    //            row["发券业务名称"] = coupon.ThirdPartyName;

    //            row["二级渠道ID"] = coupon.ThirdPartyItemID;
    //            row["三级渠道ID"] = coupon.BussinessID;
    //            row["发券业务类型"] = pic.Name;

    //            row["核销商场ID"] = coupon.OperatorMallID;
    //            row["核销商场名称"] = coupon.OperatorMallName;
    //            row["核销商户ID"] = coupon.OperatorShopID;
    //            row["核销商户名称"] = coupon.OperatorShopName;
    //            row["核销人ID"] = coupon.OperatorID;
    //            row["核销人名称"] = coupon.OperatorName;
    //            row["核销时间"] = coupon.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss");

    //            table.Rows.Add(row);
    //        }
    //    }

    //    /// <summary>
    //    /// 创建一个DataTable
    //    /// </summary>
    //    /// <returns></returns>
    //    private DataTable CreateTable()
    //    {
    //        DataTable table = new DataTable();

    //        table.Columns.Add("券ID", typeof(long));
    //        table.Columns.Add("券码", typeof(string));
    //        table.Columns.Add("商场券模板编号", typeof(string));
    //        table.Columns.Add("券名称", typeof(string));
    //        table.Columns.Add("券类型", typeof(string));
    //        table.Columns.Add("有效期开始时间", typeof(string));
    //        table.Columns.Add("有效期结束时间", typeof(string));
    //        table.Columns.Add("用户UID", typeof(long));
    //        table.Columns.Add("会员手机号", typeof(string));
    //        table.Columns.Add("发券时间", typeof(string));
    //        table.Columns.Add("发券业务ID", typeof(string));
    //        table.Columns.Add("发券业务名称", typeof(string));

    //        table.Columns.Add("二级渠道ID", typeof(string));
    //        table.Columns.Add("三级渠道ID", typeof(string));
    //        table.Columns.Add("发券业务类型", typeof(string));

    //        table.Columns.Add("核销商场ID", typeof(long));
    //        table.Columns.Add("核销商场名称", typeof(string));
    //        table.Columns.Add("核销商户ID", typeof(long));
    //        table.Columns.Add("核销商户名称", typeof(string));
    //        table.Columns.Add("核销人ID", typeof(long));
    //        table.Columns.Add("核销人名称", typeof(string));
    //        table.Columns.Add("核销时间", typeof(string));

    //        return table;
    //    }


    //    #region 券生命周期数据导出
    //    /// <summary>
    //    /// 处理本批次券生命周期数据
    //    /// </summary>
    //    /// <param name="couponLifeList"></param>
    //    /// <param name="table"></param>
    //    /// <returns></returns>
    //    private async Task HandleCouponLifeList(List<CouponLifeCycle> couponLifeList, List<CardVoucherInfo> couponList, DataTable table)
    //    {
    //        //生成DataTable
    //        foreach (CouponLifeCycle couponLife in couponLifeList)
    //        {
    //            CardVoucherInfo coupon = couponList.First(x => x.ID == couponLife.CardVoucherInfoID);

    //            DataRow row = table.NewRow();
    //            row["券ID"] = couponLife.CardVoucherInfoID;
    //            row["券码"] = coupon.VCode;
    //            row["操作商场ID"] = couponLife.OperatMallID;
    //            row["操作商场名"] = couponLife.OperatMallName;
    //            row["商户ID"] = couponLife.ShopID;
    //            row["用户ID"] = couponLife.UserID;
    //            if (couponLife.CancelTypeList != null && couponLife.CancelTypeList.Count > 0)
    //            {
    //                row["撤销核销原因"] = string.Join(",", couponLife.CancelTypeList);
    //            }
    //            else
    //            {
    //                row["撤销核销原因"] = "";
    //            }
    //            row["撤销核销原因描述"] = couponLife.CancelDesc;
    //            row["变更节点类型"] = couponLife.ChangeType.Description();
    //            row["变更渠道"] = couponLife.ChangeChannel.Description();
    //            row["变更人ID"] = couponLife.ChangePeopleID;
    //            row["变更人名"] = couponLife.ChangePeople;
    //            row["变更时间"] = couponLife.ChangeTime.ToString("yyyy-MM-dd HH:mm:ss");

    //            table.Rows.Add(row);
    //        }
    //    }

    //    /// <summary>
    //    /// 创建一个DataTable
    //    /// </summary>
    //    /// <returns></returns>
    //    private DataTable CreateCouponLifeTable()
    //    {
    //        DataTable table = new DataTable();

    //        table.Columns.Add("券ID", typeof(long));
    //        table.Columns.Add("券码", typeof(string));
    //        table.Columns.Add("操作商场ID", typeof(long));
    //        table.Columns.Add("操作商场名", typeof(string));
    //        table.Columns.Add("商户ID", typeof(long));
    //        table.Columns.Add("用户ID", typeof(long));
    //        table.Columns.Add("撤销核销原因", typeof(string));
    //        table.Columns.Add("撤销核销原因描述", typeof(string));
    //        table.Columns.Add("变更节点类型", typeof(string));
    //        table.Columns.Add("变更渠道", typeof(string));
    //        table.Columns.Add("变更人ID", typeof(long));
    //        table.Columns.Add("变更人名", typeof(string));
    //        table.Columns.Add("变更时间", typeof(string));

    //        return table;
    //    }
    //    #endregion
    //}
}
