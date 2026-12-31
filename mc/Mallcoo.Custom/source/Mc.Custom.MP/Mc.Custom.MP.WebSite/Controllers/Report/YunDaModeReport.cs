using Mc.Custom.MP.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public partial class ReportController : BaseController
    {
        /// <summary>
        /// 长沙运达汇报表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> YunDaMode()
        {
            return View();
        }
        /// <summary>
        /// 长沙运达汇-销售总表
        /// </summary>
        /// <returns></returns>
        private async Task<Tuple<List<string>, List<Models.Report.YunDaMode.ShopSalesTotalItemModel>>> YunDaModeSalesReport(long mallId, string dateType, string startDate, string endDate)
        {
            var tasks = new List<Task>();

            var shopSalesTotalRequest = new BIAPIClient.ContractModel.YunDaMode.ShopSalesTotalRequest();
            shopSalesTotalRequest.DateType = dateType;
            shopSalesTotalRequest.StartDate = startDate;
            shopSalesTotalRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, shopSalesTotalRequest);
            var shopSalesTotalResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.ShopSalesTotalModel>(shopSalesTotalRequest);
            tasks.Add(shopSalesTotalResponse);

            var mallcardSalesTotalRequest = new BIAPIClient.ContractModel.YunDaMode.MallCardSalesTotalRequest();
            mallcardSalesTotalRequest.DateType = dateType;
            mallcardSalesTotalRequest.StartDate = startDate;
            mallcardSalesTotalRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, mallcardSalesTotalRequest);
            var mallcardSalesTotalResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.MallCardSalesTotalModel>(mallcardSalesTotalRequest);
            tasks.Add(mallcardSalesTotalResponse);

            var mallcardSalesGroupByLevelRequest = new BIAPIClient.ContractModel.YunDaMode.MallCardSalesGroupByLevelRequest();
            mallcardSalesGroupByLevelRequest.DateType = dateType;
            mallcardSalesGroupByLevelRequest.StartDate = startDate;
            mallcardSalesGroupByLevelRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, mallcardSalesGroupByLevelRequest);
            var mallcardSalesGroupByLevelResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.MallCardSalesGroupByLevelModel>(mallcardSalesGroupByLevelRequest);
            tasks.Add(mallcardSalesGroupByLevelResponse);

            var centerAmountRequest = new BIAPIClient.ContractModel.YunDaMode.CenterAmountRequest();
            centerAmountRequest.DateType = dateType;
            centerAmountRequest.StartDate = startDate;
            centerAmountRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, centerAmountRequest);
            var centerAmountResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.CenterOrAutonomousAmountModel>(centerAmountRequest);
            tasks.Add(centerAmountResponse);

            var autonomousAmountRequest = new BIAPIClient.ContractModel.YunDaMode.AutonomousAmountRequest();
            autonomousAmountRequest.DateType = dateType;
            autonomousAmountRequest.StartDate = startDate;
            autonomousAmountRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, autonomousAmountRequest);
            var autonomousAmountResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.CenterOrAutonomousAmountModel>(autonomousAmountRequest);
            tasks.Add(autonomousAmountResponse);

            var leasePostAmountRequest = new BIAPIClient.ContractModel.YunDaMode.LeasePosAmountRequest();
            leasePostAmountRequest.DateType = dateType;
            leasePostAmountRequest.StartDate = startDate;
            leasePostAmountRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, leasePostAmountRequest);
            var leasePostAmountResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.CenterOrAutonomousAmountModel>(leasePostAmountRequest);
            tasks.Add(leasePostAmountResponse);

            await Task.WhenAll(tasks);


            var mallcardRes = await ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId,
            });
            List<string> mallcardTitles = null;
            if (mallcardRes.Code == 1)
            {
                mallcardTitles = mallcardRes.Data.Select(o => o.Title).OrderBy(o => o)
                    .ToList();
            }


            var result = shopSalesTotalResponse.Result.ToDictionary(o => o.day_dim, o => new Models.Report.YunDaMode.ShopSalesTotalItemModel
            {
                Date = o.day_dim,
                AmountTotal = o.total_amount_sum_1001,
            });
            foreach (var item in mallcardSalesTotalResponse.Result)
            {
                if (!result.ContainsKey(item.day_dim))
                {
                    result.Add(item.day_dim, new Models.Report.YunDaMode.ShopSalesTotalItemModel() { Date = item.day_dim });
                }
                result[item.day_dim].MallCardSalesAmountTotal = item.order_total_price_sum_25001;
                result[item.day_dim].MallCardSalesCount = item.distinct_totalcount_25001;
            }

            if (mallcardTitles == null)
            {
                mallcardTitles = (from o in mallcardSalesGroupByLevelResponse.Result
                                  select o._membercard_dim).Distinct().OrderBy(o => o).ToList();
            }


            foreach (var item in autonomousAmountResponse.Result)
            {
                if (!result.ContainsKey(item.day_dim))
                {
                    result.Add(item.day_dim, new Models.Report.YunDaMode.ShopSalesTotalItemModel() { Date = item.day_dim });
                }
                var resultItem = result[item.day_dim];
                resultItem.AutonomousAmount = item.total_amount_sum_1001;
            }
            foreach (var item in centerAmountResponse.Result)
            {
                if (!result.ContainsKey(item.day_dim))
                {
                    result.Add(item.day_dim, new Models.Report.YunDaMode.ShopSalesTotalItemModel() { Date = item.day_dim });
                }
                var resultItem = result[item.day_dim];
                resultItem.CenterAmount = item.total_amount_sum_1001;
            }
            foreach (var item in leasePostAmountResponse.Result)
            {
                if (!result.ContainsKey(item.day_dim))
                {
                    result.Add(item.day_dim, new Models.Report.YunDaMode.ShopSalesTotalItemModel() { Date = item.day_dim });
                }
                var resultItem = result[item.day_dim];
                resultItem.LeasePosAmount = item.total_amount_sum_1001;
            }

            foreach (var item in mallcardSalesGroupByLevelResponse.Result)
            {
                try
                {
                    if (!result.ContainsKey(item.day_dim))
                    {
                        result.Add(item.day_dim, new Models.Report.YunDaMode.ShopSalesTotalItemModel() { Date = item.day_dim });
                    }
                    var resultItem = result[item.day_dim];
                    result[item.day_dim].MallCardSalesGroupByLevel.Add(item._membercard_dim, new Models.Report.YunDaMode.ShopSalesTotalMallCardItemModel()
                    {
                        Amount = item.order_total_price_sum_25001,
                        MallCardTitle = item._membercard_dim,
                        Rate = resultItem.MallCardSalesAmountTotal == 0 ? "100%" : (item.order_total_price_sum_25001 / resultItem.MallCardSalesAmountTotal).ToString("P2"),
                        Count = item.distinct_totalcount_25001,
                    });
                }
                catch (Exception ex)
                {
                    throw new Exception(JsonConvert.SerializeObject(item));
                }
            }
            return new Tuple<List<string>, List<Models.Report.YunDaMode.ShopSalesTotalItemModel>>(mallcardTitles, result.Values.OrderBy(o => o.Date).ToList());
        }
        /// <summary>
        /// 长沙运达汇-销售总表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> YunDaModeSalesReportDetail(long mallId, string dateType, string startDate, string endDate)
        {
            var reportData = await YunDaModeSalesReport(mallId, dateType, startDate, endDate);
            return View(reportData);
        }
        /// <summary>
        /// 长沙运达汇-销售总表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> YunDaModeSalesReportExport(long mallId, string dateType, string startDate, string endDate)
        {
            var datas = await YunDaModeSalesReport(mallId, dateType, startDate, endDate);

            if (datas.Item2.Count == 0)
            {
                return Json(new { code = "error", message = "无数据" }, JsonRequestBehavior.AllowGet);
            }
            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);

                var cellStyleCenter = workbook.CreateCellStyle();
                cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;


                headerRow.CreateCell(0).SetCellValue("日期");
                headerRow.CreateCell(1).SetCellValue("总销售");
                headerRow.CreateCell(2).SetCellValue("会员销售");
                headerRow.CreateCell(3).SetCellValue("会员销售占比");
                headerRow.CreateCell(4).SetCellValue("会员消费人数");
                for (int i = 0; i < datas.Item1.Count; i++)
                {
                    headerRow.CreateCell(5 + (i * 3)).SetCellValue($"{datas.Item1[i]}销售");
                    headerRow.CreateCell(6 + (i * 3)).SetCellValue($"{datas.Item1[i]}销售占比");
                    headerRow.CreateCell(7 + (i * 3)).SetCellValue($"{datas.Item1[i]}消费人数");
                }
                headerRow.CreateCell(8 + ((datas.Item1.Count - 1) * 3)).SetCellValue("不用pos机自收银");
                headerRow.CreateCell(9 + ((datas.Item1.Count - 1) * 3)).SetCellValue("公共收银");
                headerRow.CreateCell(10 + ((datas.Item1.Count - 1) * 3)).SetCellValue("租赁收银机");

                int index = 1;
                foreach (var item in datas.Item2)
                {
                    var dataRow = sheet.CreateRow(index);
                    dataRow.CreateCell(0).SetCellValue(item.Date);
                    dataRow.CreateCell(1).SetCellValue(item.AmountTotal.ToString());
                    dataRow.CreateCell(2).SetCellValue(item.MallCardSalesAmountTotal.ToString());
                    dataRow.CreateCell(3).SetCellValue(item.MallCardSalesRate);
                    dataRow.CreateCell(4).SetCellValue(item.MallCardSalesCount);
                    foreach (var mallcard in datas.Item1)
                    {
                        for (int i = 0; i < datas.Item1.Count; i++)
                        {
                            if (item.MallCardSalesGroupByLevel.ContainsKey(datas.Item1[i]))
                            {
                                var _mallcardData = item.MallCardSalesGroupByLevel[datas.Item1[i]];
                                dataRow.CreateCell(5 + (i * 3)).SetCellValue(_mallcardData.Amount.ToString());
                                dataRow.CreateCell(6 + (i * 3)).SetCellValue(_mallcardData.Rate);
                                dataRow.CreateCell(7 + (i * 3)).SetCellValue(_mallcardData.Count);
                            }
                        }
                    }
                    dataRow.CreateCell(8 + ((datas.Item1.Count - 1) * 3)).SetCellValue(item.AutonomousAmount.ToString());
                    dataRow.CreateCell(9 + ((datas.Item1.Count - 1) * 3)).SetCellValue(item.CenterAmount.ToString());
                    dataRow.CreateCell(10 + ((datas.Item1.Count - 1) * 3)).SetCellValue(item.LeasePosAmount.ToString());

                    index++;
                }
                workbook.Write(memoryStream);
                var fileName = $"销售总表 {DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.xlsx";
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        /// 长沙运达汇-销售报表-分商户
        /// </summary>
        /// <returns></returns>
        private async Task<Tuple<List<string>, List<Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel>>> YunDaModeSalesByShopReport(long mallId, string dateType, string startDate, string endDate)
        {
            var tasks = new List<Task>();

            var shopSalesTotalGroupByShopRequest = new BIAPIClient.ContractModel.YunDaMode.ShopSalesTotalGroupByShopRequest();
            shopSalesTotalGroupByShopRequest.DateType = dateType;
            shopSalesTotalGroupByShopRequest.StartDate = startDate;
            shopSalesTotalGroupByShopRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, shopSalesTotalGroupByShopRequest);
            var shopSalesTotalGroupByShopResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.ShopSalesTotalGroupByShopItemModel>(shopSalesTotalGroupByShopRequest);
            tasks.Add(shopSalesTotalGroupByShopResponse);

            var mallcardSalesGroupByShopRequest = new BIAPIClient.ContractModel.YunDaMode.MallCardSalesGroupByShopRequest();
            mallcardSalesGroupByShopRequest.DateType = dateType;
            mallcardSalesGroupByShopRequest.StartDate = startDate;
            mallcardSalesGroupByShopRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, mallcardSalesGroupByShopRequest);
            var mallcardSalesGroupByShopResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.MallCardSalesGroupByShopItemModel>(mallcardSalesGroupByShopRequest);
            tasks.Add(mallcardSalesGroupByShopResponse);

            var mallcardSalesGroupByShopAndLevelRequest = new BIAPIClient.ContractModel.YunDaMode.MallCardSalesGroupByShopAndLevelRequest();
            mallcardSalesGroupByShopAndLevelRequest.DateType = dateType;
            mallcardSalesGroupByShopAndLevelRequest.StartDate = startDate;
            mallcardSalesGroupByShopAndLevelRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, mallcardSalesGroupByShopAndLevelRequest);
            var mallcardSalesGroupByShopAndLevelResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.MallCardSalesGroupByShopAndLevelItemModel>(mallcardSalesGroupByShopAndLevelRequest);
            tasks.Add(mallcardSalesGroupByShopAndLevelResponse);

            var centerAmountRequest = new BIAPIClient.ContractModel.YunDaMode.CenterAmountGroupByShopRequest();
            centerAmountRequest.DateType = dateType;
            centerAmountRequest.StartDate = startDate;
            centerAmountRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, centerAmountRequest);
            var centerAmountResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.CenterOrAutonomousAmountGroupByShopModel>(centerAmountRequest);
            tasks.Add(centerAmountResponse);

            var autonomousAmountRequest = new BIAPIClient.ContractModel.YunDaMode.AutonomousAmountGroupByShopRequest();
            autonomousAmountRequest.DateType = dateType;
            autonomousAmountRequest.StartDate = startDate;
            autonomousAmountRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, autonomousAmountRequest);
            var autonomousAmountResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.CenterOrAutonomousAmountGroupByShopModel>(autonomousAmountRequest);
            tasks.Add(autonomousAmountResponse);

            var leasePostAmountRequest = new BIAPIClient.ContractModel.YunDaMode.LeasePosAmountGroupByShopRequest();
            leasePostAmountRequest.DateType = dateType;
            leasePostAmountRequest.StartDate = startDate;
            leasePostAmountRequest.EndDate = endDate;
            await BIBusiness.GetBIRequest(mallId, leasePostAmountRequest);
            var leasePostAmountResponse = BIBusiness.BIAPI_New<BIAPIClient.ContractModel.YunDaMode.CenterOrAutonomousAmountGroupByShopModel>(leasePostAmountRequest);
            tasks.Add(leasePostAmountResponse);

            await Task.WhenAll(tasks);

            var mallcardRes = await ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId,
            });
            List<string> mallcardTitles = null;
            if (mallcardRes.Code == 1)
            {
                mallcardTitles = mallcardRes.Data.Select(o => o.Title).OrderBy(o => o)
                    .ToList();
            }
            if (mallcardTitles == null)
            {
                mallcardTitles = (from o in mallcardSalesGroupByShopAndLevelResponse.Result
                                  select o._membercard_dim).Distinct().OrderBy(o => o).ToList();
            }
#if DEBUG
            mallcardTitles = (from o in mallcardSalesGroupByShopAndLevelResponse.Result
                              select o._membercard_dim).Distinct().OrderBy(o => o).ToList();
#endif

            var resultDic = new Dictionary<string, Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel>();

            foreach (var o in shopSalesTotalGroupByShopResponse.Result)
            {
                var key = $"{o.day_dim}_sid_{o._shop_id_dim}";
                if (!resultDic.ContainsKey(key))
                {
                    resultDic.Add(key,
                    new Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel()
                    {
                        Date = o.day_dim,
                        ShopName = o.shopname_dim,
                        ShopNo = o.shop_no_dim = $"sid_{o._shop_id_dim}",
                        //AmountTotal = o.total_amount_sum_1001,
                        //AmountTotalLoop = o.total_amount_sum_1001_loop ?? 0,
                        //AmountTotalLoopValue = o.total_amount_sum_1001_value ?? 0,
                        //MallCardSalesAmountTotal = o.payment_amount_sum_1004,
                    });
                }
                var resultItem = resultDic[key];
                resultItem.AmountTotal += o.total_amount_sum_1001;
                resultItem.AmountTotalLoop += o.total_amount_sum_1001_loop ?? 0;
                resultItem.AmountTotalLoopValue += o.total_amount_sum_1001_value ?? 0;
                //resultItem.MallCardSalesAmountTotal += o.payment_amount_sum_1004;
            }
            //自主收银
            foreach (var item in autonomousAmountResponse.Result)
            {
                var key = $"{item.day_dim}_sid_{item._shop_id_dim}";
                if (resultDic.ContainsKey(key))
                {
                    //resultDic.Add(key, new Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel() { Date = item.day_dim, ShopNo = item._shop_id_dim });
                    var resultItem = resultDic[key];
                    resultItem.AutonomousAmount = item.total_amount_sum_1001;
                }
            }
            //集中收银
            foreach (var item in centerAmountResponse.Result)
            {
                var key = $"{item.day_dim}_sid_{item._shop_id_dim}";
                if (resultDic.ContainsKey(key))
                {
                    //resultDic.Add(key, new Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel() { Date = item.day_dim, ShopNo = item._shop_id_dim });
                    var resultItem = resultDic[key];
                    resultItem.CenterAmount = item.total_amount_sum_1001;
                }
            }
            //租借收银
            foreach (var item in leasePostAmountResponse.Result)
            {
                var key = $"{item.day_dim}_sid_{item._shop_id_dim}";
                if (resultDic.ContainsKey(key))
                {
                    //resultDic.Add(key, new Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel() { Date = item.day_dim, ShopNo = item._shop_id_dim });
                    var resultItem = resultDic[key];
                    resultItem.LeasePosAmount = item.total_amount_sum_1001;
                }
            }
            //throw new Exception(JsonConvert.SerializeObject(centerAmountResponse.Result));
            //各商户
            foreach (var item in mallcardSalesGroupByShopResponse.Result)
            {
                var key = $"{item.day_dim}_{item.shop_no_dim}";
                if (!resultDic.ContainsKey(key))
                {
                    resultDic.Add(key, new Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel()
                    {
                        Date = item.day_dim,
                        ShopName = item.shop_shopname_dim,
                        ShopNo = item.shop_no_dim
                    });
                }
                var resultItem = resultDic[key];
                resultItem.MallCardSalesCount = item.distinct_totalcount_25001;
                resultItem.MallCardSalesAmountTotal = item.order_total_price_sum_25001;
                //同比
                resultItem.MallCardSalesAmountTotalLoop = item.order_total_price_sum_25001_loop ?? 0;
                resultItem.MallCardSalesAmountTotalValue = item.order_total_price_sum_25001_value ?? 0;
                //环比
                resultItem.MallCardSalesAmountTotalCircle = item.order_total_price_sum_25001_circle_loop ?? 0;
                resultItem.MallCardSalesAmountTotalCircleValue = item.order_total_price_sum_25001_circle_value ?? 0;

                resultItem.MallCardSalesPrice = item.custommeasure51_25001;
                resultItem.MallCardSalesOrderCount = item.order_product_amount_sum_25001;
                resultItem.MallCardSalesOrderCountCircleValue = item.order_product_amount_sum_25001_circle_value;
                resultItem.MallCardSalesAmountTotal = item.order_total_price_sum_25001;
            }
            //各商户和会员等级
            foreach (var item in mallcardSalesGroupByShopAndLevelResponse.Result)
            {
                var key = $"{item.day_dim}_{item.shop_no_dim}";
                if (!resultDic.ContainsKey(key))
                {
                    resultDic.Add(key, new Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel() { Date = item.day_dim });
                }
                var resultItem = resultDic[key];
                try
                {
                    resultItem.MallCardSalesGroupByLevel.Add(item._membercard_dim, new Models.Report.YunDaMode.ShopSalesTotalGroupByShopMallCardItemModel()
                    {
                        MallCardTitle = item._membercard_dim,
                        Amount = item.order_total_price_sum_25001,
                        Count = item.distinct_totalcount_25001,
                        Price = item.atv_25001,
                        Circle = item.order_total_price_sum_25001_loop ?? 0,
                        CircleValue = item.order_total_price_sum_25001_value ?? 0,
                        Rate = resultItem.MallCardSalesAmountTotal == 0 ? "100%" : (item.order_total_price_sum_25001 / resultItem.MallCardSalesAmountTotal).ToString("P2"),
                    });
                }
                catch (Exception ex)
                {
                    throw new Exception(JsonConvert.SerializeObject(mallcardSalesGroupByShopAndLevelResponse.Result));
                }
            }
            return new Tuple<List<string>, List<Models.Report.YunDaMode.ShopSalesTotalGroupByShopItemModel>>(mallcardTitles, resultDic.Values.OrderBy(o => o.Date).ThenBy(o => o.ShopNo).ToList());
        }
        /// <summary>
        /// 长沙运达汇-销售报表-分商户
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> YunDaModeSalesByShopReportDetail(long mallId, string dateType, string startDate, string endDate)
        {
            var reportData = await YunDaModeSalesByShopReport(mallId, dateType, startDate, endDate);
            return View(reportData);
        }
        /// <summary>
        /// 长沙运达汇-销售报表-分商户
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> YunDaModeSalesByShopReportExport(long mallId, string dateType, string startDate, string endDate)
        {
            try
            {
                var datas = await YunDaModeSalesByShopReport(mallId, dateType, startDate, endDate);

                if (datas.Item2.Count == 0)
                {
                    return Json(new { code = "error", message = "无数据" }, JsonRequestBehavior.AllowGet);
                }
                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;


                    headerRow.CreateCell(0).SetCellValue("日期");
                    headerRow.CreateCell(1).SetCellValue("店铺编号");
                    headerRow.CreateCell(2).SetCellValue("店铺名称");

                    headerRow.CreateCell(3).SetCellValue("总销售");
                    headerRow.CreateCell(4).SetCellValue("总销售同比");
                    headerRow.CreateCell(5).SetCellValue("总销售同比(%)");

                    headerRow.CreateCell(6).SetCellValue("会员销售");
                    headerRow.CreateCell(7).SetCellValue("会员销售占比");
                    headerRow.CreateCell(8).SetCellValue("会员销售环比增长(%)");
                    headerRow.CreateCell(9).SetCellValue("年会员销售同比增长(%)");

                    headerRow.CreateCell(10).SetCellValue("会员客单价");
                    headerRow.CreateCell(11).SetCellValue("会员消售总笔数");
                    headerRow.CreateCell(12).SetCellValue("会员消售总笔数环比值");

                    for (int i = 0; i < datas.Item1.Count; i++)
                    {
                        headerRow.CreateCell(13 + (i * 5)).SetCellValue($"{datas.Item1[i]}销售");
                        headerRow.CreateCell(14 + (i * 5)).SetCellValue($"{datas.Item1[i]}销售占比");
                        headerRow.CreateCell(15 + (i * 5)).SetCellValue($"{datas.Item1[i]}销售环比增长");
                        headerRow.CreateCell(16 + (i * 5)).SetCellValue($"{datas.Item1[i]}销售环比值(上期)");
                        headerRow.CreateCell(17 + (i * 5)).SetCellValue($"{datas.Item1[i]}客单价");
                    }

                    headerRow.CreateCell(18 + ((datas.Item1.Count - 1) * 5)).SetCellValue("不用pos机自收银");
                    headerRow.CreateCell(19 + ((datas.Item1.Count - 1) * 5)).SetCellValue("公共收银");
                    headerRow.CreateCell(20 + ((datas.Item1.Count - 1) * 5)).SetCellValue("租赁收银机");

                    int index = 1;
                    foreach (var item in datas.Item2)
                    {
                        var dataRow = sheet.CreateRow(index);
                        dataRow.CreateCell(0).SetCellValue(item.Date);
                        dataRow.CreateCell(1).SetCellValue(item.ShopNo);
                        dataRow.CreateCell(2).SetCellValue(item.ShopName);

                        dataRow.CreateCell(3).SetCellValue(item.AmountTotal.ToString());
                        dataRow.CreateCell(4).SetCellValue(item.AmountTotalLoopValue.ToString());
                        dataRow.CreateCell(5).SetCellValue(item.AmountTotalLoop.ToString("P2"));

                        dataRow.CreateCell(6).SetCellValue(item.MallCardSalesAmountTotal.ToString());
                        dataRow.CreateCell(7).SetCellValue(item.MallCardSalesRate);
                        dataRow.CreateCell(8).SetCellValue(item.MallCardSalesAmountTotalCircle.ToString("P2"));
                        dataRow.CreateCell(9).SetCellValue(item.MallCardSalesAmountTotalLoop.ToString("P2"));

                        dataRow.CreateCell(10).SetCellValue(item.MallCardSalesPrice.ToString());
                        dataRow.CreateCell(11).SetCellValue(item.MallCardSalesOrderCount.ToString());
                        dataRow.CreateCell(12).SetCellValue(item.MallCardSalesOrderCountCircleValue.ToString());
                        foreach (var mallcard in datas.Item1)
                        {
                            for (int i = 0; i < datas.Item1.Count; i++)
                            {
                                if (item.MallCardSalesGroupByLevel.ContainsKey(datas.Item1[i]))
                                {
                                    var _mallcardData = item.MallCardSalesGroupByLevel[datas.Item1[i]];
                                    dataRow.CreateCell(13 + (i * 5)).SetCellValue(_mallcardData.Amount.ToString());
                                    dataRow.CreateCell(14 + (i * 5)).SetCellValue(_mallcardData.Rate);
                                    dataRow.CreateCell(15 + (i * 5)).SetCellValue(_mallcardData.Circle.ToString("P2"));
                                    dataRow.CreateCell(16 + (i * 5)).SetCellValue(_mallcardData.CircleValue.ToString());
                                    dataRow.CreateCell(17 + (i * 5)).SetCellValue(_mallcardData.Price.ToString());
                                }
                            }
                        }
                        dataRow.CreateCell(18 + ((datas.Item1.Count - 1) * 5)).SetCellValue(item.AutonomousAmount.ToString());
                        dataRow.CreateCell(19 + ((datas.Item1.Count - 1) * 5)).SetCellValue(item.CenterAmount.ToString());
                        dataRow.CreateCell(20 + ((datas.Item1.Count - 1) * 5)).SetCellValue(item.LeasePosAmount.ToString());

                        index++;
                    }
                    workbook.Write(memoryStream);
                    var fileName = $"店铺销售统计表 {DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.xlsx";
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = ex.Message + "," + ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}