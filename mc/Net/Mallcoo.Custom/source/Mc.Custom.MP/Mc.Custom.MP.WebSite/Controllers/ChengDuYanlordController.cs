using Mc.Custom.MP.WebSite.Common;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.MallTrade;
using Mc.Custom.MP.WebSite.Util;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ChengDuYanlordController : BaseController
    {
        // GET: ChengDuYanlord
        [CheckPermission(PermissionList.ChengDuYanlordTradeStatistic)]
        public ActionResult MallTradeStatistic(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<ActionResult> MallTradeStatisticSourceView(long mid, DateTime? StartTime, DateTime? EndTime)
        {
            if (!StartTime.HasValue)
            {
                StartTime = DateTime.Now.AddDays(-31);
            }
            if (!EndTime.HasValue)
            {
                EndTime = DateTime.Now;
            }
            List<TradeStatisticsModel> tradeStatistics = new List<TradeStatisticsModel>();
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetMallTradeStatistic",
                Args = new List<string> { mid.ToString(), StartTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") }
            })).ConfigureAwait(false);
            if (result.Code == 1)
            {
                var mallShop = result.Data.Response.ToJsonObject<MallShopTradeModel>();
                if (mallShop == null || mallShop.Data == null || mallShop.Data.DayTradeStatistics == null || !mallShop.Data.DayTradeStatistics.Any())
                {
                    return View(tradeStatistics);
                }
                else
                {
                    mallShop.Data.DayTradeStatistics.ForEach(f =>
                    {
                        f.ShopTradeStatistics.ForEach(s =>
                        {
                            s.ProductTradeStatistics.ForEach(p =>
                            {
                                TradeStatisticsModel trade = new TradeStatisticsModel
                                {
                                    Day = f.Day.StrToDateTime(),
                                    ShopId = s.ShopId,
                                    ShopName = s.ShopName,
                                    PostFee = s.PostFee - s.BackPostFee,
                                    ProductAmountTotal = s.ProductTradeStatistics.Sum(o=>o.TotalSaleAmount) - s.PostFee,
                                    ProductID = p.ProductID,
                                    ProductName = p.ProductName,
                                    BuyerCount = p.BuyerCount,
                                    SaleCount = p.SaleCount,
                                    TotalSaleAmount = p.TotalSaleAmount,
                                    TotalRefundAmount = p.TotalRefundAmount,
                                    TotalGetAmount = p.TotalGetAmount,
                                    TotalRefundCount = p.TotalRefundCount,
                                    Amount = p.TotalSaleAmount - p.TotalRefundAmount
                                };
                                tradeStatistics.Add(trade);
                            });
                        });
                    });
                }
            }
            else
            {
                return View(tradeStatistics);
            }
            var data = tradeStatistics.OrderBy(f => f.Day).ThenBy(s => s.ShopName).ToList();
            return View(data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExportTradeStatistics(long mid, DateTime? StartTime, DateTime? EndTime)
        {
            if (!StartTime.HasValue)
            {
                StartTime = DateTime.Now.AddDays(-31);
            }
            if (!EndTime.HasValue)
            {
                EndTime = DateTime.Now;
            }
            List<TradeStatisticsModel> tradeStatistics = new List<TradeStatisticsModel>();
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetMallTradeStatistic",
                Args = new List<string> { mid.ToString(), StartTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") }
            })).ConfigureAwait(false);
            if (result.Code == 1)
            {
                var mallShop = result.Data.Response.ToJsonObject<MallShopTradeModel>();
                mallShop.Data.DayTradeStatistics.ForEach(f =>
                {
                    f.ShopTradeStatistics.ForEach(s =>
                    {
                        s.ProductTradeStatistics.ForEach(p =>
                        {
                            TradeStatisticsModel trade = new TradeStatisticsModel
                            {
                                Day = f.Day.StrToDateTime(),
                                ShopId = s.ShopId,
                                ShopName = s.ShopName,
                                PostFee = s.PostFee - s.BackPostFee,
                                ProductAmountTotal = s.ProductTradeStatistics.Sum(o => o.TotalSaleAmount) - s.PostFee,
                                ProductID = p.ProductID,
                                ProductName = p.ProductName,
                                BuyerCount = p.BuyerCount,
                                SaleCount = p.SaleCount,
                                TotalSaleAmount = p.TotalSaleAmount,
                                TotalRefundAmount = p.TotalRefundAmount,
                                TotalGetAmount = p.TotalGetAmount,
                                TotalRefundCount = p.TotalRefundCount,
                                Amount = p.TotalSaleAmount - p.TotalRefundAmount
                            };
                            tradeStatistics.Add(trade);
                        });
                    });
                });
            }
            var data = tradeStatistics.OrderBy(f => f.Day).ThenBy(s => s.ShopName).ToList();
            using (var stream = new ExportUtil().Export(GetTradeStatisticsDataTable(data), 2, 0, 0, true))
            {
                var fileName = string.Format("电商交易订单记录{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        /// <summary>
        /// 拼装数据
        /// </summary>
        /// <param name="tradeStatistics"></param>
        /// <returns></returns>
        public static DataTable GetTradeStatisticsDataTable(List<TradeStatisticsModel> tradeStatistics)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单时间", typeof(string));
            dt.Columns.Add("订单状态", typeof(string));
            dt.Columns.Add("店铺名", typeof(string));
            dt.Columns.Add("商品金额", typeof(string));
            dt.Columns.Add("运费金额", typeof(string));
            dt.Columns.Add("商品名称", typeof(string));
            dt.Columns.Add("交易人数", typeof(string));
            dt.Columns.Add("交易数量", typeof(string));
            dt.Columns.Add("购买商品价格(金额)", typeof(string));
            dt.Columns.Add("已退款金额", typeof(string));
            dt.Columns.Add("已退款笔数", typeof(string));
            dt.Columns.Add("实收金额", typeof(string));

            if (tradeStatistics != null)
            {
                if (tradeStatistics.Any())
                {
                    DataRow drSum = dt.NewRow();
                    drSum["订单时间"] = "总计";
                    drSum["订单状态"] = "";
                    drSum["店铺名"] = "";
                    drSum["商品金额"] = tradeStatistics.GroupBy(o => new { o.Day, o.ShopName }).Sum(s => s.First().ProductAmountTotal).ToString();
                    drSum["运费金额"] = tradeStatistics.GroupBy(o => new { o.Day, o.ShopName }).Sum(s => s.First().PostFee).ToString();
                    drSum["商品名称"] = "";
                    drSum["交易人数"] = tradeStatistics.Sum(s => s.BuyerCount).ToString();
                    drSum["交易数量"] = tradeStatistics.Sum(s => s.SaleCount).ToString();
                    drSum["购买商品价格(金额)"] = tradeStatistics.Sum(s => s.TotalSaleAmount).ToString();
                    drSum["已退款金额"] = tradeStatistics.Sum(s => s.TotalRefundAmount).ToString();
                    drSum["已退款笔数"] = tradeStatistics.Sum(s => s.TotalRefundCount).ToString();
                    drSum["实收金额"] = tradeStatistics.Sum(s => s.Amount).ToString();
                    dt.Rows.Add(drSum);
                }
                foreach (var trade in tradeStatistics)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单时间"] = trade.Day.ToString("yyyy-MM-dd");
                    dr["订单状态"] = "成功交易订单";
                    dr["店铺名"] = trade.ShopName;
                    dr["商品金额"] = trade.ProductAmountTotal;
                    dr["运费金额"] = trade.PostFee;
                    dr["商品名称"] = trade.ProductName;
                    dr["交易人数"] = trade.BuyerCount.ToString();
                    dr["交易数量"] = trade.SaleCount.ToString();
                    dr["购买商品价格(金额)"] = trade.TotalSaleAmount.ToString();
                    dr["已退款金额"] = trade.TotalRefundAmount.ToString();
                    dr["已退款笔数"] = trade.TotalRefundCount.ToString();
                    dr["实收金额"] = trade.Amount.ToString();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

    }
}