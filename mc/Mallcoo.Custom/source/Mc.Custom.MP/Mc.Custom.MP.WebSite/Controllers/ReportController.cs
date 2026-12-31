using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Report;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Newtonsoft.Json;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Mc.Custom.MP.Repository.BI;
using MongoDB.Repository;
using Mc.Custom.Entity.BI;
using NPOI.HSSF.UserModel;
using Mc.Custom.Entity.MallStatistics;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public partial class ReportController : BaseController
    {
        const string OSSKey = "custom.mp.mallcoo.cn/Report/";
        CardMemberShipLevelCountRepository cardMemberShipLevelCountRepository => RepositoryContainer.Resolve<CardMemberShipLevelCountRepository>();
        Lazy<DownloadCenterBusiness> DownloadCenterBusiness => new Lazy<DownloadCenterBusiness>(() =>
        {
            var _b = new DownloadCenterBusiness();
            SetCurrentUserToBusiness(_b);
            return _b;
        });

        #region 天汇
        [CheckPermission(PermissionList.TianHuiReport)]
        public async Task<ActionResult> TianHuiReport()
        {
            DateTime dt = DateTime.Now;  //当前时间  
            int week = Convert.ToInt32(dt.DayOfWeek);
            week = week == 0 ? 7 : week;
            DateTime startWeek = dt.AddDays(1 - Convert.ToInt32(dt.DayOfWeek.ToString("d")));  //本周周一  
            DateTime endWeek = startWeek.AddDays(6);
            DateTime lastStartWeek = dt.AddDays(1 - week - 7);//上周星期一
            DateTime lastEndweek = dt.AddDays(7 - week - 7);//上周星期天
            DateTime lastBeforeWeekStart = lastStartWeek.AddDays(-7);
            DateTime lastBeforeWeekEnd = lastEndweek.AddDays(-7);
            ViewBag.LastBeforeWeekStart = lastBeforeWeekStart.ToString("yyyy-MM-dd");
            ViewBag.LastBeforeWeekEnd = lastBeforeWeekEnd.ToString("yyyy-MM-dd");
            ViewBag.LastStartWeek = lastStartWeek.ToString("yyyy-MM-dd");
            ViewBag.LastEndweek = lastEndweek.ToString("yyyy-MM-dd");
            return View();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// 
        [CheckPermission(PermissionList.TianHuiReport)]
        public async Task<ActionResult> ShopMemberConsumeMoneyReport(DateTime StartTime, DateTime EndTime)
        {
            // 点击按钮日期  类型 走不同Ajax实现数据加载 和下载Excel

            DateTime start = Convert.ToDateTime(StartTime.ToShortDateString());
            DateTime end = Convert.ToDateTime(EndTime.ToShortDateString());
            TimeSpan sp = end.Subtract(start);
            var start_time_last = DateTime.Now;
            var end_time_last = DateTime.Now;
            if (sp.Days > 7)
            {
                start_time_last = StartTime.AddMonths(-1);
                end_time_last = EndTime.AddMonths(-1);

            }
            else
            {
                DateTime currentTime = StartTime;
                int week = Convert.ToInt32(currentTime.DayOfWeek);
                week = week == 0 ? 7 : week;
                //获取上周星期一/星期天
                start_time_last = currentTime.AddDays(1 - week - 7);//上周星期一
                end_time_last = currentTime.AddDays(7 - week - 7);//上周星期天
            }
            JavaScriptSerializer Serializer = new JavaScriptSerializer();
            long configMallID = 11219L;
            //获取BI接口配置
            var biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ShopMemberConsume");
            if (biRequestConfig == null)
            {
                throw new NotSupportedException("未配置当前请求【ShopMemberConsume】");
            }
            var tasks = new List<Task>();

            //上上周数据
            var shopMemberConsumeMoneyLastBeforeWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = start_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = end_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });
            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.OrderByDescending(x => x.payment_amount_sum_25001).ToList();
            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                custommeasure51_25001 = x.custommeasure51_25001,
                payment_amount_sum_25001 = x.payment_amount_sum_25001

            }).ToList();

            //上周数据
            var shopMemberConsumeMoneyLastWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = StartTime.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = EndTime.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });

            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.payment_amount_sum_25001).ToList();
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                custommeasure51_25001 = x.custommeasure51_25001,
                payment_amount_sum_25001 = x.payment_amount_sum_25001,
                totalcount_25001 = x.totalcount_25001

            }).ToList();
            var totalMoney = shopMemberConsumeMoneyLastWeekList.Sum(x => x.payment_amount_sum_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.payment_amount_sum_25001).Take(10).ToList();
            var top10Money = shopMemberConsumeMoneyLastWeekList.Sum(x => x.payment_amount_sum_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                rank = shopMemberConsumeMoneyLastBeforeWeekList.Where(u => u.shop_shopname_dim == x.shop_shopname_dim).Select(u => u.idx).FirstOrDefault() - shopMemberConsumeMoneyLastWeekList.Where(w => w.shop_shopname_dim == x.shop_shopname_dim).Select(w => w.idx).FirstOrDefault(),
                totalcount_25001 = x.totalcount_25001,
                payment_amount_sum_25001 = x.payment_amount_sum_25001,
                custommeasure51_25001 = x.custommeasure51_25001,

                payment_amount_sum_25001_occ = (x.payment_amount_sum_25001) / shopMemberConsumeMoneyLastWeekList.Sum(w => w.payment_amount_sum_25001)

            }).ToList();
            var ArrowList = shopMemberConsumeMoneyLastWeekList;
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("idx", typeof(int));
            dataTable.Columns.Add("shop_shopname_dim", typeof(string));
            dataTable.Columns.Add("rank", typeof(string));
            dataTable.Columns.Add("payment_amount_sum_25001", typeof(decimal));
            dataTable.Columns.Add("custommeasure51_25001", typeof(decimal));
            dataTable.Columns.Add("payment_amount_sum_25001_occ", typeof(decimal));
            shopMemberConsumeMoneyLastWeekList.ForEach(r =>
            {
                var dr = dataTable.NewRow();
                dr["idx"] = r.idx;
                dr["shop_shopname_dim"] = r.shop_shopname_dim;
                if (r.rank < 0)
                {
                    dr["rank"] = "↓" + r.rank;
                }
                else if (r.rank > 0)
                {
                    dr["rank"] = "↑" + r.rank;
                }

                dr["payment_amount_sum_25001"] = r.payment_amount_sum_25001;
                dr["custommeasure51_25001"] = r.custommeasure51_25001;
                dr["payment_amount_sum_25001_occ"] = r.payment_amount_sum_25001_occ;

                dataTable.Rows.Add(dr);
            });
            var vipPercentPoint = (top10Money / totalMoney);


            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(1, 35 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 25 * 256);
                sheet.SetColumnWidth(4, 18 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                IFont font1 = workbook.CreateFont();
                moneyStyle.SetFont(font1);
                IDataFormat dataformat = workbook.CreateDataFormat();
                moneyStyle.DataFormat = dataformat.GetFormat("￥#,##0.00");

                ICellStyle arrowLow = workbook.CreateCellStyle();
                arrowLow.FillForegroundColor = IndexedColors.Pink.Index;
                arrowLow.FillPattern = FillPattern.SolidForeground;

                ICellStyle arrowHigh = workbook.CreateCellStyle();
                arrowHigh.FillForegroundColor = IndexedColors.BrightGreen.Index;
                arrowHigh.FillPattern = FillPattern.SolidForeground;


                ICellStyle pecentStyle = workbook.CreateCellStyle();
                pecentStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                pecentStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                pecentStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00%");
                foreach (DataColumn column in dataTable.Columns)
                {
                    //表头格式
                    var _cell = headerRow.CreateCell(column.Ordinal);
                    if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                    {
                        _cell.CellStyle = moneyStyle;

                    }
                    else
                    {
                        _cell.CellStyle = cellStyleAllCenter;
                    }
                    if (column.Caption == "payment_amount_sum_25001_occ")
                    {
                        _cell.CellStyle = pecentStyle;
                    }

                    _cell.SetCellValue(column.ColumnName);
                }
                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 5));
                headerRow.Cells[0].SetCellValue("排序");
                headerRow.Cells[1].SetCellValue("店铺名");
                headerRow.Cells[2].SetCellValue("排名对比上周");
                headerRow.Cells[3].SetCellValue("月度会员消费金额");
                headerRow.Cells[4].SetCellValue("会员客单价");
                headerRow.Cells[5].SetCellValue("Vip消费占总比");
                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 1);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                        {
                            _cell.CellStyle = moneyStyle;
                        }
                        else
                        {
                            _cell.CellStyle = cellStyleAllCenter;
                        }
                        if (column.Caption == "rank")
                        {

                            if (row.ItemArray[2].ToString().StartsWith("↑"))
                            {
                                _cell.CellStyle = arrowHigh;

                            }
                            if (row.ItemArray[2].ToString().StartsWith("↓"))
                            {
                                _cell.CellStyle = arrowLow;

                            }
                        }
                        if (column.Caption == "payment_amount_sum_25001_occ")
                        {
                            _cell.CellStyle = pecentStyle;
                        }
                        //数据类型判断
                        var type = row[column].GetType().Name;
                        switch (type)
                        {
                            case "Decimal":
                                _cell.SetCellValue((double)row.Field<decimal>(column));
                                break;
                            case "Int32":
                                _cell.SetCellValue((double)row.Field<int>(column));
                                break;
                            case "Int64":
                                _cell.SetCellValue((double)row.Field<long>(column));
                                break;
                            case "String":
                                _cell.SetCellValue((string)row.Field<string>(column));
                                break;
                            default:
                                //_cell.SetCellValue(row[column].ToString());
                                string _t = row[column].ToString();
                                if (string.IsNullOrWhiteSpace(_t))
                                {
                                    _cell.SetCellValue(0);
                                }
                                else
                                {
                                    _cell.SetCellValue(_t);
                                }
                                break;
                        }
                    }
                    if (row == dataTable.Rows[dataTable.Rows.Count - 1])
                    {
                        var rowCount = sheet.CreateRow(dataTable.Rows.Count + 1);//追加一行统计列
                        sheet.AddMergedRegion(new CellRangeAddress(dataTable.Rows.Count + 1, dataTable.Rows.Count + 1, 2, 4));
                        var cellEnd1 = rowCount.CreateCell(0);//创建单元格
                        var cellEnd2 = rowCount.CreateCell(1);
                        var cellEnd3 = rowCount.CreateCell(2);
                        var cellEnd4 = rowCount.CreateCell(5);
                        cellEnd1.CellStyle = cellStyleAllCenter;
                        cellEnd2.CellStyle = cellStyleAllCenter;
                        cellEnd3.CellStyle = moneyStyle;
                        cellEnd4.CellStyle = pecentStyle;
                        cellEnd1.SetCellValue("合计");
                        cellEnd2.SetCellValue("Top10商户会员消费总额");
                        string CellFormulaString1 = Convert.ToString(totalMoney);
                        double CellFormulaString2 = Convert.ToDouble(vipPercentPoint);
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(2).SetCellFormula(CellFormulaString1);//赋值表达式
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(5).SetCellValue(CellFormulaString2);
                    }

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("店铺会员消费Top10(按消费金额排名{0}-{1}) {2}.xlsx", StartTime.ToString("yyyy_MM_dd"), EndTime.ToString("yyyy_MM_dd"), DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        [CheckPermission(PermissionList.TianHuiReport)]
        public async Task<ActionResult> ShopMemberConsumeCountReport(DateTime StartTime, DateTime EndTime)
        {
            DateTime start = Convert.ToDateTime(StartTime.ToShortDateString());
            DateTime end = Convert.ToDateTime(EndTime.ToShortDateString());
            TimeSpan sp = end.Subtract(start);
            var start_time_last = DateTime.Now;
            var end_time_last = DateTime.Now;
            if (sp.Days > 7)
            {
                start_time_last = StartTime.AddMonths(-1);
                end_time_last = EndTime.AddMonths(-1);

            }
            else
            {
                DateTime currentTime = StartTime;
                int week = Convert.ToInt32(currentTime.DayOfWeek);
                week = week == 0 ? 7 : week;
                //获取上周星期一/星期天
                start_time_last = currentTime.AddDays(1 - week - 7);//上周星期一
                end_time_last = currentTime.AddDays(7 - week - 7);//上周星期天
            }

            JavaScriptSerializer Serializer = new JavaScriptSerializer();
            //上周数据
            long configMallID = 11219L;
            //获取BI接口配置
            var biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ShopMemberConsume");
            if (biRequestConfig == null)
            {
                throw new NotSupportedException("未配置当前请求【ShopMemberConsume】");
            }
            var tasks = new List<Task>();

            var shopMemberConsumeMoneyLastWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = StartTime.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = EndTime.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.totalcount_25001).ToList();
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                custommeasure51_25001 = x.custommeasure51_25001,
                totalcount_25001 = x.totalcount_25001,

            }).ToList();

            var shopMemberConsumeMoneyLastBeforeWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = start_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = end_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });


            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.OrderByDescending(x => x.totalcount_25001).ToList();
            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,

                totalcount_25001 = x.totalcount_25001

            }).ToList();


            var totalCount = shopMemberConsumeMoneyLastWeekList.Sum(x => x.totalcount_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.totalcount_25001).Take(10).ToList();
            var top10Count = shopMemberConsumeMoneyLastWeekList.Sum(x => x.totalcount_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                rank = shopMemberConsumeMoneyLastBeforeWeekList.Where(u => u.shop_shopname_dim == x.shop_shopname_dim).Select(u => u.idx).FirstOrDefault() - shopMemberConsumeMoneyLastWeekList.Where(w => w.shop_shopname_dim == x.shop_shopname_dim).Select(w => w.idx).FirstOrDefault(),
                totalcount_25001 = x.totalcount_25001,
                custommeasure51_25001 = x.custommeasure51_25001,
                totalcount_25001_occ = decimal.Parse(Convert.ToString(x.totalcount_25001 * 1.0 / shopMemberConsumeMoneyLastWeekList.Sum(w => w.totalcount_25001))),
            }).ToList();

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("idx", typeof(int));
            dataTable.Columns.Add("shop_shopname_dim", typeof(string));
            dataTable.Columns.Add("rank", typeof(string));
            dataTable.Columns.Add("totalcount_25001", typeof(decimal));
            dataTable.Columns.Add("custommeasure51_25001", typeof(decimal));
            dataTable.Columns.Add("totalcount_25001_occ", typeof(decimal));
            try
            {
                shopMemberConsumeMoneyLastWeekList.ForEach(r =>
                {
                    var dr = dataTable.NewRow();
                    dr["idx"] = r.idx;
                    dr["shop_shopname_dim"] = r.shop_shopname_dim;
                    if (r.rank < 0)
                    {
                        dr["rank"] = "↓" + r.rank;
                    }
                    else if (r.rank > 0)
                    {
                        dr["rank"] = "↑" + r.rank;
                    }

                    dr["totalcount_25001"] = r.totalcount_25001;
                    dr["custommeasure51_25001"] = r.custommeasure51_25001;
                    dr["totalcount_25001_occ"] = r.totalcount_25001_occ;

                    dataTable.Rows.Add(dr);
                });
            }
            catch (Exception ex)
            {

                throw;
            }

            double vipPercentPoint = (top10Count * 1.0 / totalCount);


            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(1, 35 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 25 * 256);
                sheet.SetColumnWidth(4, 18 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                IFont font1 = workbook.CreateFont();
                moneyStyle.SetFont(font1);
                IDataFormat dataformat = workbook.CreateDataFormat();
                moneyStyle.DataFormat = dataformat.GetFormat("￥#,##0.00");
                ICellStyle arrowLow = workbook.CreateCellStyle();
                arrowLow.FillForegroundColor = IndexedColors.Pink.Index;
                arrowLow.FillPattern = FillPattern.SolidForeground;

                ICellStyle arrowHigh = workbook.CreateCellStyle();
                arrowHigh.FillForegroundColor = IndexedColors.BrightGreen.Index;
                arrowHigh.FillPattern = FillPattern.SolidForeground;


                ICellStyle pecentStyle = workbook.CreateCellStyle();
                pecentStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                pecentStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                pecentStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00%");
                foreach (DataColumn column in dataTable.Columns)
                {
                    //表头格式
                    var _cell = headerRow.CreateCell(column.Ordinal);
                    if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                    {
                        _cell.CellStyle = moneyStyle;

                    }
                    else if (column.Caption == "totalcount_25001_occ")
                    {
                        _cell.CellStyle = pecentStyle;
                    }
                    else
                    {
                        _cell.CellStyle = cellStyleAllCenter;
                    }

                    _cell.SetCellValue(column.ColumnName);
                }
                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 5));
                headerRow.Cells[0].SetCellValue("排序");
                headerRow.Cells[1].SetCellValue("店铺名");
                headerRow.Cells[2].SetCellValue("排名对比上周");
                headerRow.Cells[3].SetCellValue("月度会员消费笔数");
                headerRow.Cells[4].SetCellValue("会员客单价");
                headerRow.Cells[5].SetCellValue("消费笔数占比");
                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 1);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                        {
                            _cell.CellStyle = moneyStyle;
                        }
                        else
                        {
                            _cell.CellStyle = cellStyleAllCenter;
                        }
                        if (column.Caption == "rank")
                        {

                            if (row.ItemArray[2].ToString().StartsWith("↑"))
                            {
                                _cell.CellStyle = arrowHigh;

                            }
                            if (row.ItemArray[2].ToString().StartsWith("↓"))
                            {
                                _cell.CellStyle = arrowLow;

                            }
                        }
                        if (column.Caption == "totalcount_25001_occ")
                        {
                            _cell.CellStyle = pecentStyle;
                        }
                        //数据类型判断
                        var type = row[column].GetType().Name;
                        switch (type)
                        {
                            case "Decimal":
                                _cell.SetCellValue((double)row.Field<decimal>(column));
                                break;
                            case "Int32":
                                _cell.SetCellValue((double)row.Field<int>(column));
                                break;
                            case "Int64":
                                _cell.SetCellValue((double)row.Field<long>(column));
                                break;
                            case "String":
                                _cell.SetCellValue((string)row.Field<string>(column));
                                break;
                            default:
                                //_cell.SetCellValue(row[column].ToString());
                                string _t = row[column].ToString();
                                if (string.IsNullOrWhiteSpace(_t))
                                {
                                    _cell.SetCellValue(0);
                                }
                                else
                                {
                                    _cell.SetCellValue(_t);
                                }
                                break;
                        }
                    }
                    if (row == dataTable.Rows[dataTable.Rows.Count - 1])
                    {
                        var rowCount = sheet.CreateRow(dataTable.Rows.Count + 1);//追加一行统计列
                        sheet.AddMergedRegion(new CellRangeAddress(dataTable.Rows.Count + 1, dataTable.Rows.Count + 1, 2, 4));
                        var cellEnd1 = rowCount.CreateCell(0);//创建单元格
                        var cellEnd2 = rowCount.CreateCell(1);
                        var cellEnd3 = rowCount.CreateCell(2);
                        var cellEnd4 = rowCount.CreateCell(5);
                        cellEnd1.CellStyle = cellStyleAllCenter;
                        cellEnd2.CellStyle = cellStyleAllCenter;
                        cellEnd3.CellStyle = cellStyleAllCenter;
                        cellEnd4.CellStyle = pecentStyle;
                        cellEnd1.SetCellValue("合计");
                        cellEnd2.SetCellValue("Top10商户会员消费总额");
                        string CellFormulaString1 = Convert.ToString(totalCount);
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(2).SetCellFormula(CellFormulaString1);//赋值表达式
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(5).SetCellValue(vipPercentPoint);
                    }

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("店铺会员消费TOP10（按消费笔数排名{0}-{1}) {2}.xlsx", StartTime.ToString("yyyy_MM_dd"), EndTime.ToString("yyyy_MM_dd"), DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        [CheckPermission(PermissionList.TianHuiReport)]
        public async Task<ActionResult> ShopSubMemberConsumeMoneyReport(DateTime StartTime, DateTime EndTime)
        {
            DateTime start = Convert.ToDateTime(StartTime.ToShortDateString());
            DateTime end = Convert.ToDateTime(EndTime.ToShortDateString());
            TimeSpan sp = end.Subtract(start);
            var start_time_last = DateTime.Now;
            var end_time_last = DateTime.Now;
            if (sp.Days > 7)
            {
                start_time_last = StartTime.AddMonths(-1);
                end_time_last = EndTime.AddMonths(-1);

            }
            else
            {
                DateTime currentTime = StartTime;
                int week = Convert.ToInt32(currentTime.DayOfWeek);
                week = week == 0 ? 7 : week;
                //获取上周星期一/星期天
                start_time_last = currentTime.AddDays(1 - week - 7);//上周星期一
                end_time_last = currentTime.AddDays(7 - week - 7);//上周星期天
            }

            JavaScriptSerializer Serializer = new JavaScriptSerializer();
            //上周数据
            long configMallID = 11219L;
            //获取BI接口配置
            var biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ShopMemberConsume");
            if (biRequestConfig == null)
            {
                throw new NotSupportedException("未配置当前请求【ShopMemberConsume】");
            }
            var tasks = new List<Task>();
            //上周数据
            var shopMemberConsumeMoneyLastWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = StartTime.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = EndTime.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.payment_amount_sum_25001).ToList();
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                custommeasure51_25001 = x.custommeasure51_25001,
                payment_amount_sum_25001 = x.payment_amount_sum_25001

            }).ToList();

            var shopMemberConsumeMoneyLastBeforeWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = start_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = end_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });

            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.OrderByDescending(x => x.payment_amount_sum_25001).ToList();
            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                custommeasure51_25001 = x.custommeasure51_25001,
                payment_amount_sum_25001 = x.payment_amount_sum_25001

            }).ToList();

            var totalMoney = shopMemberConsumeMoneyLastWeekList.Sum(x => x.payment_amount_sum_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.payment_amount_sum_25001).Take(10).ToList();
            var top10Money = shopMemberConsumeMoneyLastWeekList.Sum(x => x.payment_amount_sum_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                rank = shopMemberConsumeMoneyLastBeforeWeekList.Where(u => u.shop_shopname_dim == x.shop_shopname_dim).Select(u => u.idx).FirstOrDefault() - shopMemberConsumeMoneyLastWeekList.Where(w => w.shop_shopname_dim == x.shop_shopname_dim).Select(w => w.idx).FirstOrDefault(),
                totalcount_25001 = x.totalcount_25001,
                payment_amount_sum_25001 = x.payment_amount_sum_25001,
                custommeasure51_25001 = x.custommeasure51_25001,

                payment_amount_sum_25001_occ = (x.payment_amount_sum_25001) / shopMemberConsumeMoneyLastWeekList.Sum(w => w.payment_amount_sum_25001)


            }).ToList();
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("idx", typeof(int));
            dataTable.Columns.Add("shop_shopname_dim", typeof(string));
            dataTable.Columns.Add("rank", typeof(string));
            dataTable.Columns.Add("payment_amount_sum_25001", typeof(decimal));
            dataTable.Columns.Add("custommeasure51_25001", typeof(decimal));
            dataTable.Columns.Add("payment_amount_sum_25001_occ", typeof(decimal));
            shopMemberConsumeMoneyLastWeekList.ForEach(r =>
            {
                var dr = dataTable.NewRow();
                dr["idx"] = r.idx;
                dr["shop_shopname_dim"] = r.shop_shopname_dim;
                if (r.rank < 0)
                {
                    dr["rank"] = "↓" + r.rank;
                }
                else if (r.rank > 0)
                {
                    dr["rank"] = "↑" + r.rank;
                }

                dr["payment_amount_sum_25001"] = r.payment_amount_sum_25001;
                dr["custommeasure51_25001"] = r.custommeasure51_25001;
                dr["payment_amount_sum_25001_occ"] = r.payment_amount_sum_25001_occ;

                dataTable.Rows.Add(dr);
            });
            decimal vipPercentPoint = (top10Money / totalMoney);


            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(1, 35 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 25 * 256);
                sheet.SetColumnWidth(4, 18 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                IFont font1 = workbook.CreateFont();
                moneyStyle.SetFont(font1);
                IDataFormat dataformat = workbook.CreateDataFormat();
                moneyStyle.DataFormat = dataformat.GetFormat("￥#,##0.00");
                ICellStyle arrowLow = workbook.CreateCellStyle();
                arrowLow.FillForegroundColor = IndexedColors.Pink.Index;
                arrowLow.FillPattern = FillPattern.SolidForeground;

                ICellStyle arrowHigh = workbook.CreateCellStyle();
                arrowHigh.FillForegroundColor = IndexedColors.BrightGreen.Index;
                arrowHigh.FillPattern = FillPattern.SolidForeground;



                ICellStyle pecentStyle = workbook.CreateCellStyle();
                pecentStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                pecentStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                pecentStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00%");
                foreach (DataColumn column in dataTable.Columns)
                {
                    //表头格式
                    var _cell = headerRow.CreateCell(column.Ordinal);
                    if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                    {
                        _cell.CellStyle = moneyStyle;

                    }
                    else if (column.Caption == "payment_amount_sum_25001_occ")
                    {
                        _cell.CellStyle = pecentStyle;
                    }
                    else
                    {
                        _cell.CellStyle = cellStyleAllCenter;
                    }

                    _cell.SetCellValue(column.ColumnName);
                }
                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 5));
                headerRow.Cells[0].SetCellValue("排序");
                headerRow.Cells[1].SetCellValue("店铺名");
                headerRow.Cells[2].SetCellValue("排名对比上周");
                headerRow.Cells[3].SetCellValue("月度会员消费金额");
                headerRow.Cells[4].SetCellValue("会员客单价");
                headerRow.Cells[5].SetCellValue("Vip消费占总比");
                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 1);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                        {
                            _cell.CellStyle = moneyStyle;
                        }
                        else
                        {
                            _cell.CellStyle = cellStyleAllCenter;
                        }
                        if (column.Caption == "rank")
                        {

                            if (row.ItemArray[2].ToString().StartsWith("↑"))
                            {
                                _cell.CellStyle = arrowHigh;

                            }
                            if (row.ItemArray[2].ToString().StartsWith("↓"))
                            {
                                _cell.CellStyle = arrowLow;

                            }
                        }
                        if (column.Caption == "payment_amount_sum_25001_occ")
                        {
                            _cell.CellStyle = pecentStyle;
                        }
                        //数据类型判断
                        var type = row[column].GetType().Name;
                        switch (type)
                        {
                            case "Decimal":
                                _cell.SetCellValue((double)row.Field<decimal>(column));
                                break;
                            case "Int32":
                                _cell.SetCellValue((double)row.Field<int>(column));
                                break;
                            case "Int64":
                                _cell.SetCellValue((double)row.Field<long>(column));
                                break;
                            case "String":
                                _cell.SetCellValue((string)row.Field<string>(column));
                                break;
                            default:
                                //_cell.SetCellValue(row[column].ToString());
                                string _t = row[column].ToString();
                                if (string.IsNullOrWhiteSpace(_t))
                                {
                                    _cell.SetCellValue(0);
                                }
                                else
                                {
                                    _cell.SetCellValue(_t);
                                }
                                break;
                        }
                    }
                    if (row == dataTable.Rows[dataTable.Rows.Count - 1])
                    {
                        var rowCount = sheet.CreateRow(dataTable.Rows.Count + 1);//追加一行统计列
                        sheet.AddMergedRegion(new CellRangeAddress(dataTable.Rows.Count + 1, dataTable.Rows.Count + 1, 2, 4));
                        var cellEnd1 = rowCount.CreateCell(0);//创建单元格
                        var cellEnd2 = rowCount.CreateCell(1);
                        var cellEnd3 = rowCount.CreateCell(2);
                        var cellEnd4 = rowCount.CreateCell(5);
                        cellEnd1.CellStyle = cellStyleAllCenter;
                        cellEnd2.CellStyle = cellStyleAllCenter;
                        cellEnd3.CellStyle = moneyStyle;
                        cellEnd4.CellStyle = pecentStyle;
                        cellEnd1.SetCellValue("合计");
                        cellEnd2.SetCellValue("Top10商户会员消费总额");
                        string CellFormulaString1 = Convert.ToString(totalMoney);
                        double CellFormulaString2 = Convert.ToDouble(vipPercentPoint);
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(2).SetCellFormula(CellFormulaString1);//赋值表达式
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(5).SetCellValue(CellFormulaString2);
                    }

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("餐饮会员消费TOP10（按消费金额排名{0}-{1}) {2}.xlsx", StartTime.ToString("yyyy_MM_dd"), EndTime.ToString("yyyy_MM_dd"), DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        [CheckPermission(PermissionList.TianHuiReport)]
        public async Task<ActionResult> ShopSubMemberConsumeCountReport(DateTime StartTime, DateTime EndTime)
        {
            DateTime start = Convert.ToDateTime(StartTime.ToShortDateString());
            DateTime end = Convert.ToDateTime(EndTime.ToShortDateString());
            TimeSpan sp = end.Subtract(start);
            var start_time_last = DateTime.Now;
            var end_time_last = DateTime.Now;
            if (sp.Days > 7)
            {
                start_time_last = StartTime.AddMonths(-1);
                end_time_last = EndTime.AddMonths(-1);

            }
            else
            {
                DateTime currentTime = StartTime;
                int week = Convert.ToInt32(currentTime.DayOfWeek);
                week = week == 0 ? 7 : week;
                //获取上周星期一/星期天
                start_time_last = currentTime.AddDays(1 - week - 7);//上周星期一
                end_time_last = currentTime.AddDays(7 - week - 7);//上周星期天
            }


            JavaScriptSerializer Serializer = new JavaScriptSerializer();
            //上周数据
            //上周数据
            long configMallID = 11219L;
            //获取BI接口配置
            var biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ShopMemberConsume");
            if (biRequestConfig == null)
            {
                throw new NotSupportedException("未配置当前请求【ShopMemberConsume】");
            }
            var tasks = new List<Task>();
            //上周数据
            var shopMemberConsumeMoneyLastWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = StartTime.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = EndTime.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });



            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.totalcount_25001).ToList();
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                custommeasure51_25001 = x.custommeasure51_25001,
                totalcount_25001 = x.totalcount_25001

            }).ToList();


            var shopMemberConsumeMoneyLastBeforeWeekList = await BIBusiness.BIAPI_New<TianHuiShopMemberConsumeModel, BIRequest>(new BIRequest()
            {
                ProjectId = biRequestConfig.ProjectId,
                APIId = biRequestConfig.APIID,
                Action = biRequestConfig.Action,
                StartDate = start_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                EndDate = end_time_last.ToString("yyyy - MM - dd HH: mm:ss"),
                APIType = biRequestConfig.APIType,
            });
            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.OrderByDescending(x => x.totalcount_25001).ToList();
            shopMemberConsumeMoneyLastBeforeWeekList = shopMemberConsumeMoneyLastBeforeWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,

                totalcount_25001 = x.totalcount_25001

            }).ToList();


            var totalCount = shopMemberConsumeMoneyLastWeekList.Sum(x => x.totalcount_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.OrderByDescending(x => x.totalcount_25001).Take(10).ToList();
            var top10Count = shopMemberConsumeMoneyLastWeekList.Sum(x => x.totalcount_25001);
            shopMemberConsumeMoneyLastWeekList = shopMemberConsumeMoneyLastWeekList.Select((x, idx) => new TianHuiShopMemberConsumeModel
            {
                idx = idx + 1,
                shop_shopname_dim = x.shop_shopname_dim,
                rank = shopMemberConsumeMoneyLastBeforeWeekList.Where(u => u.shop_shopname_dim == x.shop_shopname_dim).Select(u => u.idx).FirstOrDefault() - shopMemberConsumeMoneyLastWeekList.Where(w => w.shop_shopname_dim == x.shop_shopname_dim).Select(w => w.idx).FirstOrDefault(),
                totalcount_25001 = x.totalcount_25001,
                custommeasure51_25001 = x.custommeasure51_25001,
                totalcount_25001_occ = decimal.Parse(Convert.ToString((x.totalcount_25001 * 1.0 / shopMemberConsumeMoneyLastWeekList.Sum(w => w.totalcount_25001)))),
            }).ToList();
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("idx", typeof(int));
            dataTable.Columns.Add("shop_shopname_dim", typeof(string));
            dataTable.Columns.Add("rank", typeof(string));
            dataTable.Columns.Add("totalcount_25001", typeof(decimal));
            dataTable.Columns.Add("custommeasure51_25001", typeof(decimal));
            dataTable.Columns.Add("totalcount_25001_occ", typeof(decimal));
            try
            {
                shopMemberConsumeMoneyLastWeekList.ForEach(r =>
                {
                    var dr = dataTable.NewRow();
                    dr["idx"] = r.idx;
                    dr["shop_shopname_dim"] = r.shop_shopname_dim;
                    if (r.rank < 0)
                    {
                        dr["rank"] = "↓" + r.rank;
                    }
                    else if (r.rank > 0)
                    {
                        dr["rank"] = "↑" + r.rank;
                    }

                    dr["totalcount_25001"] = r.totalcount_25001;
                    dr["custommeasure51_25001"] = r.custommeasure51_25001;
                    dr["totalcount_25001_occ"] = r.totalcount_25001_occ;

                    dataTable.Rows.Add(dr);
                });
            }
            catch (Exception ex)
            {

                throw;
            }

            double vipPercentPoint = (top10Count * 1.0 / totalCount);


            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(1, 35 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 25 * 256);
                sheet.SetColumnWidth(4, 18 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                IFont font1 = workbook.CreateFont();
                moneyStyle.SetFont(font1);
                IDataFormat dataformat = workbook.CreateDataFormat();
                moneyStyle.DataFormat = dataformat.GetFormat("￥#,##0.00");
                ICellStyle arrowLow = workbook.CreateCellStyle();
                arrowLow.FillForegroundColor = IndexedColors.Pink.Index;
                arrowLow.FillPattern = FillPattern.SolidForeground;

                ICellStyle arrowHigh = workbook.CreateCellStyle();
                arrowHigh.FillForegroundColor = IndexedColors.BrightGreen.Index;
                arrowHigh.FillPattern = FillPattern.SolidForeground;


                ICellStyle pecentStyle = workbook.CreateCellStyle();
                pecentStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                pecentStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                pecentStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.00%");
                foreach (DataColumn column in dataTable.Columns)
                {
                    //表头格式
                    var _cell = headerRow.CreateCell(column.Ordinal);
                    if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                    {
                        _cell.CellStyle = moneyStyle;

                    }
                    else if (column.Caption == "totalcount_25001_occ")
                    {
                        _cell.CellStyle = pecentStyle;
                    }
                    else
                    {
                        _cell.CellStyle = cellStyleAllCenter;
                    }

                    _cell.SetCellValue(column.ColumnName);
                }
                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 5));
                headerRow.Cells[0].SetCellValue("排序");
                headerRow.Cells[1].SetCellValue("店铺名");
                headerRow.Cells[2].SetCellValue("排名对比上周");
                headerRow.Cells[3].SetCellValue("月度会员消费笔数");
                headerRow.Cells[4].SetCellValue("会员客单价");
                headerRow.Cells[5].SetCellValue("消费笔数占比");
                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 1);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption == "payment_amount_sum_25001" || column.Caption == "custommeasure51_25001")
                        {
                            _cell.CellStyle = moneyStyle;
                        }
                        else
                        {
                            _cell.CellStyle = cellStyleAllCenter;
                        }
                        if (column.Caption == "rank")
                        {

                            if (row.ItemArray[2].ToString().StartsWith("↑"))
                            {
                                _cell.CellStyle = arrowHigh;

                            }
                            if (row.ItemArray[2].ToString().StartsWith("↓"))
                            {
                                _cell.CellStyle = arrowLow;

                            }
                        }
                        if (column.Caption == "totalcount_25001_occ")
                        {
                            _cell.CellStyle = pecentStyle;
                        }
                        //数据类型判断
                        var type = row[column].GetType().Name;
                        switch (type)
                        {
                            case "Decimal":
                                _cell.SetCellValue((double)row.Field<decimal>(column));
                                break;
                            case "Int32":
                                _cell.SetCellValue((double)row.Field<int>(column));
                                break;
                            case "Int64":
                                _cell.SetCellValue((double)row.Field<long>(column));
                                break;
                            case "String":
                                _cell.SetCellValue((string)row.Field<string>(column));
                                break;
                            default:
                                //_cell.SetCellValue(row[column].ToString());
                                string _t = row[column].ToString();
                                if (string.IsNullOrWhiteSpace(_t))
                                {
                                    _cell.SetCellValue(0);
                                }
                                else
                                {
                                    _cell.SetCellValue(_t);
                                }
                                break;
                        }
                    }
                    if (row == dataTable.Rows[dataTable.Rows.Count - 1])
                    {
                        var rowCount = sheet.CreateRow(dataTable.Rows.Count + 1);//追加一行统计列
                        sheet.AddMergedRegion(new CellRangeAddress(dataTable.Rows.Count + 1, dataTable.Rows.Count + 1, 2, 4));
                        var cellEnd1 = rowCount.CreateCell(0);//创建单元格
                        var cellEnd2 = rowCount.CreateCell(1);
                        var cellEnd3 = rowCount.CreateCell(2);
                        var cellEnd4 = rowCount.CreateCell(5);
                        cellEnd1.CellStyle = cellStyleAllCenter;
                        cellEnd2.CellStyle = cellStyleAllCenter;
                        cellEnd3.CellStyle = cellStyleAllCenter;
                        cellEnd4.CellStyle = pecentStyle;
                        cellEnd1.SetCellValue("合计");
                        cellEnd2.SetCellValue("Top10商户会员消费总额");
                        string CellFormulaString1 = Convert.ToString(totalCount);
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(2).SetCellFormula(CellFormulaString1);//赋值表达式
                        sheet.GetRow(dataTable.Rows.Count + 1).GetCell(5).SetCellValue(vipPercentPoint);
                    }

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("餐饮会员消费TOP10（按消费笔数排名{0}-{1}) {2}.xlsx", StartTime.ToString("yyyy_MM_dd"), EndTime.ToString("yyyy_MM_dd"), DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        [CheckPermission(PermissionList.TianHuiReport)]
        public async Task<ActionResult> CardLevelCountReport(DateTime StartTime, DateTime EndTime)
        {
            EndTime = EndTime.AddHours(24);
            var CardLevelListCount = await cardMemberShipLevelCountRepository.GetListAsync(x => x.Date >= StartTime && x.Date <= EndTime);
            CardMemberShipLevelCount cardMemberShipLevelCount = new CardMemberShipLevelCount();
            if (CardLevelListCount.Count == 0)
            {
                cardMemberShipLevelCount.MasonryMemberCount = 0;
                cardMemberShipLevelCount.PlatinumMemberCount = 0;
                cardMemberShipLevelCount.RespectingMemberCount = 0;
                cardMemberShipLevelCount.TotalCount = 0;
                cardMemberShipLevelCount.ElectronicMemberCount = 0;
            }
            else
            {
                cardMemberShipLevelCount.MasonryMemberCount = CardLevelListCount.Sum(x => x.MasonryMemberCount);
                cardMemberShipLevelCount.PlatinumMemberCount = CardLevelListCount.Sum(x => x.PlatinumMemberCount);
                cardMemberShipLevelCount.RespectingMemberCount = CardLevelListCount.Sum(x => x.RespectingMemberCount);
                cardMemberShipLevelCount.TotalCount = CardLevelListCount.Sum(x => x.TotalCount);
                cardMemberShipLevelCount.ElectronicMemberCount = CardLevelListCount.Sum(x => x.ElectronicMemberCount);
            }



            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("TotalCount", typeof(long));
            //dataTable.Columns.Add("ElectronicMemberCount", typeof(long));
            //dataTable.Columns.Add("RespectingMemberCount", typeof(long));
            //dataTable.Columns.Add("PlatinumMemberCount", typeof(long));
            //dataTable.Columns.Add("MasonryMemberCount", typeof(long));

            var dr = dataTable.NewRow();
            dr["TotalCount"] = cardMemberShipLevelCount.TotalCount;
            //dr["ElectronicMemberCount"] = cardMemberShipLevelCount.ElectronicMemberCount;
            // dr["RespectingMemberCount"] = cardMemberShipLevelCount.RespectingMemberCount;
            // dr["PlatinumMemberCount"] = cardMemberShipLevelCount.RespectingMemberCount;
            // dr["MasonryMemberCount"] = cardMemberShipLevelCount.MasonryMemberCount;

            dataTable.Rows.Add(dr);

            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                IDataFormat dataformat = workbook.CreateDataFormat();
                cellStyleAllCenter.DataFormat = dataformat.GetFormat("#,##");
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(1, 35 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 25 * 256);
                sheet.SetColumnWidth(4, 18 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                IFont font1 = workbook.CreateFont();
                moneyStyle.SetFont(font1);

                ICellStyle firstStyle = workbook.CreateCellStyle();
                firstStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.CenterSelection;

                firstStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                ICellStyle arrowLow = workbook.CreateCellStyle();
                arrowLow.FillForegroundColor = IndexedColors.Pink.Index;
                arrowLow.FillPattern = FillPattern.SolidForeground;

                ICellStyle arrowHigh = workbook.CreateCellStyle();
                arrowHigh.FillForegroundColor = IndexedColors.BrightGreen.Index;
                arrowHigh.FillPattern = FillPattern.SolidForeground;

                foreach (DataColumn column in dataTable.Columns)
                {
                    //表头格式
                    var _cell = headerRow.CreateCell(column.Ordinal);
                    _cell.SetCellValue(column.ColumnName);
                }
                sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 1));
                headerRow.Cells[0].SetCellValue("查询时间:" + StartTime.ToShortDateString().ToString() + "--" + EndTime.ToShortDateString().ToString());
                //headerRow.Cells[1].SetCellValue("电子会员");
                //headerRow.Cells[2].SetCellValue("尊享会员");
                //headerRow.Cells[3].SetCellValue("铂金会员");
                //headerRow.Cells[4].SetCellValue("钻石会员");
                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 1);
                    //foreach (DataColumn column in dataTable.Columns)
                    //{
                    //    var _cell = dataRow.CreateCell(column.Ordinal);
                    //    //数据类型判断
                    //    var type = row[column].GetType().Name;
                    //    switch (type)
                    //    {
                    //        case "Decimal":
                    //            _cell.SetCellValue((double)row.Field<decimal>(column));
                    //            break;
                    //        case "Int32":
                    //            _cell.SetCellValue((double)row.Field<int>(column));
                    //            break;
                    //        case "Int64":
                    //            _cell.SetCellValue((double)row.Field<long>(column));
                    //            break;
                    //        case "long":
                    //            _cell.SetCellValue((long)row.Field<long>(column));
                    //            break;
                    //        default:
                    //            //_cell.SetCellValue(row[column].ToString());
                    //            string _t = row[column].ToString();
                    //            if (string.IsNullOrWhiteSpace(_t))
                    //            {
                    //                _cell.SetCellValue(0);
                    //            }
                    //            else
                    //            {
                    //                _cell.SetCellValue(_t);
                    //            }
                    //            break;
                    //    }
                    //}
                    if (row == dataTable.Rows[dataTable.Rows.Count - 1])
                    {
                        var firstRowCount = sheet.CreateRow(dataTable.Rows.Count);//追加一行统计列
                        sheet.AddMergedRegion(new CellRangeAddress(dataTable.Rows.Count, dataTable.Rows.Count, 0, 1));
                        var fitstCellEnd1 = firstRowCount.CreateCell(0);


                        fitstCellEnd1.CellStyle = cellStyleAllCenter;
                        fitstCellEnd1.SetCellValue("会员卡人数等级分布");

                        var textRowCount = sheet.CreateRow(dataTable.Rows.Count + 1);//追加一行统计列
                        var textCellEnd1 = textRowCount.CreateCell(0);
                        var textCellEnd2 = textRowCount.CreateCell(1);
                        textCellEnd1.CellStyle = cellStyleAllCenter;
                        textCellEnd2.CellStyle = cellStyleAllCenter;
                        textCellEnd1.SetCellValue("会员卡名称");
                        textCellEnd2.SetCellValue("人数");


                        var totalRowCount = sheet.CreateRow(dataTable.Rows.Count + 2);//追加一行统计列
                        var totalCellEnd1 = totalRowCount.CreateCell(0);
                        var totalCellEnd2 = totalRowCount.CreateCell(1);
                        totalCellEnd1.CellStyle = cellStyleAllCenter;
                        totalCellEnd2.CellStyle = cellStyleAllCenter;
                        totalCellEnd1.SetCellValue("总计");
                        sheet.GetRow(dataTable.Rows.Count + 2).GetCell(1).SetCellFormula(Convert.ToString(cardMemberShipLevelCount.TotalCount));

                        var electronicRowCount = sheet.CreateRow(dataTable.Rows.Count + 3);//追加一行统计列
                        var electronicCellEnd1 = electronicRowCount.CreateCell(0);
                        var electronicCellEnd2 = electronicRowCount.CreateCell(1);
                        electronicCellEnd1.CellStyle = cellStyleAllCenter;
                        electronicCellEnd2.CellStyle = cellStyleAllCenter;
                        electronicCellEnd1.SetCellValue("电子会员");
                        sheet.GetRow(dataTable.Rows.Count + 3).GetCell(1).SetCellFormula(Convert.ToString(cardMemberShipLevelCount.ElectronicMemberCount));

                        var respectingRowCount = sheet.CreateRow(dataTable.Rows.Count + 4);//追加一行统计列
                        var respectingCellEnd11 = respectingRowCount.CreateCell(0);
                        var respectingCellEnd12 = respectingRowCount.CreateCell(1);
                        respectingCellEnd11.CellStyle = cellStyleAllCenter;
                        respectingCellEnd12.CellStyle = cellStyleAllCenter;
                        respectingCellEnd11.SetCellValue("尊享会员");
                        sheet.GetRow(dataTable.Rows.Count + 4).GetCell(1).SetCellFormula(Convert.ToString(cardMemberShipLevelCount.RespectingMemberCount));


                        var platinumRowCount = sheet.CreateRow(dataTable.Rows.Count + 5);//追加一行统计列
                        var platinumCellEnd11 = platinumRowCount.CreateCell(0);
                        var platinumCellEnd12 = platinumRowCount.CreateCell(1);
                        platinumCellEnd11.CellStyle = cellStyleAllCenter;
                        platinumCellEnd12.CellStyle = cellStyleAllCenter;
                        platinumCellEnd11.SetCellValue("铂金会员");
                        sheet.GetRow(dataTable.Rows.Count + 5).GetCell(1).SetCellFormula(Convert.ToString(cardMemberShipLevelCount.PlatinumMemberCount));



                        var masonryRowCount = sheet.CreateRow(dataTable.Rows.Count + 6);//追加一行统计列
                        var masonryRowCountCellEnd11 = masonryRowCount.CreateCell(0);
                        var masonryRowCountCellEnd12 = masonryRowCount.CreateCell(1);
                        masonryRowCountCellEnd11.CellStyle = cellStyleAllCenter;
                        masonryRowCountCellEnd12.CellStyle = cellStyleAllCenter;
                        masonryRowCountCellEnd11.SetCellValue("钻石会员");
                        sheet.GetRow(dataTable.Rows.Count + 6).GetCell(1).SetCellFormula(Convert.ToString(cardMemberShipLevelCount.MasonryMemberCount));
                    }



                    workbook.Write(memoryStream);
                    var fileName = string.Format("会员卡等级人数(会员卡等级人数{0}-{1}) {2}.xlsx", StartTime.ToString("yyyy_MM_dd"), EndTime.ToString("yyyy_MM_dd"), DateTime.Now.ToString("yyyy_MM_dd"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);

                }
            }
            return View();
        }
        #endregion

        #region 太古里
        //迁移到Report/TaikooLiReport.cs中
        #endregion                              


        #region 兴业太古汇
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditReportList)]
        public ActionResult XYTGHGiftCouponAuditReport(long mallId)
        {
            return View();
        }
        [CheckPermission(PermissionList.XYTGHGiftCouponAuditReportList)]
        public async Task<ActionResult> XYTGHGiftCouponAuditReportListView(long mallId, string jsFunc, string cardVoucherRuleNo, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {

            //获取活动列表
            var activitys = await CouponBusiness.GetXYTGHGiftCouponSettingListGroupByActivity(mallId, cardVoucherRuleNo, couponName, activityId, activityName, giftId, giftName, startStartTime: startTime, endEndTime: endTime, pageIndex: pageIndex, pageSize: pageSize);

            //获取对应的审计设置
            var audits = await CouponBusiness.GetXYTGHGiftCouponAuditSettingList(mallId, activitys.Item2.Select(o => o.ID));

            foreach (var activity in activitys.Item2)
            {
                var audit = audits.Find(o => o.XYTGHGiftCouponSettingID == activity.ID);
                if (audit != null)
                {
                    activity.Updator = audit.Updator;
                    activity.UpdatorID = audit.UpdatorID;
                    activity.UpdateTime = audit.UpdateTime;
                }
                else
                {
                    activity.Updator = "";
                    activity.UpdatorID = 0;
                    activity.UpdateTime = null;
                }
            }
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)activitys.Item1, jsFunc + "({0})");

            ViewBag.DataList = activitys.Item2;
            ViewBag.pager = pager;
            return View(activitys.Item2);
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponAuditReportExport)]
        public async Task<ActionResult> XYTGHGiftCouponAuditReportDetail(long mallId, long settingId)
        {
            var setting = await CouponBusiness.GetXYTGHGiftCouponSetting(mallId, settingId);
            var list = await CouponBusiness.GetXYTGHGiftCouponAuditSettingList(mallId, settingId);
            if (setting == null || list == null || list.Count == 0)
            {
                return View(new List<List<XYTGHGiftCouponAuditModel>>());
            }
            var result = await GetXYTGHGiftCouponAuditReportData(mallId, setting, list);
            return View(result);
        }

        [CheckPermission(PermissionList.XYTGHGiftCouponAuditReportExport)]
        public async Task<ActionResult> XYTGHGiftCouponAuditReportExport(long mallId, long settingId)
        {
            var setting = await CouponBusiness.GetXYTGHGiftCouponSetting(mallId, settingId);
            var list = await CouponBusiness.GetXYTGHGiftCouponAuditSettingList(mallId, settingId);
            if (setting == null || list == null || list.Count == 0)
            {
                return Json(new { code = "error", message = "无数据" }, JsonRequestBehavior.AllowGet);
            }
            var datas = await GetXYTGHGiftCouponAuditReportData(mallId, setting, list);

            if (datas.Count() == 0)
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


                headerRow.CreateCell(0).SetCellValue("商家");
                headerRow.CreateCell(1).SetCellValue("券名称");
                headerRow.CreateCell(2).SetCellValue("核销数量");
                headerRow.CreateCell(3).SetCellValue("成本价");
                headerRow.CreateCell(4).SetCellValue("折扣");
                headerRow.CreateCell(5).SetCellValue("补贴");
                headerRow.CreateCell(6).SetCellValue("最终结算价");

                double allTotalAmount = 0;
                int index = 1;
                foreach (var shop in datas)
                {
                    double totalAmount = 0;
                    foreach (var item in shop)
                    {
                        var dataRow = sheet.CreateRow(index);
                        double amount = (item.Discount == 0 ? item.Cost - item.DiscountedPrice : item.Cost * item.Discount) * item.Count;
                        dataRow.CreateCell(0).SetCellValue(item.ShopName);
                        dataRow.CreateCell(1).SetCellValue(item.CouponName);
                        dataRow.CreateCell(2).SetCellValue(item.Count);
                        dataRow.CreateCell(3).SetCellValue(item.Cost);
                        dataRow.CreateCell(4).SetCellValue(item.Discount);
                        dataRow.CreateCell(5).SetCellValue(item.DiscountedPrice);
                        dataRow.CreateCell(6).SetCellValue(amount);
                        totalAmount += amount;

                        index++;
                    }
                    var dataRow2 = sheet.CreateRow(index);
                    dataRow2.CreateCell(0).SetCellValue("小计");
                    dataRow2.CreateCell(6).SetCellValue(totalAmount);
                    index++;
                    allTotalAmount += totalAmount;
                }
                var dataRow3 = sheet.CreateRow(index);
                dataRow3.CreateCell(0).SetCellValue("总计");
                dataRow3.CreateCell(6).SetCellValue(allTotalAmount);
                workbook.Write(memoryStream);
                var fileName = string.Format($"{setting.ActivityName}-券审计报表 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }

        private async Task<List<List<XYTGHGiftCouponAuditModel>>> GetXYTGHGiftCouponAuditReportData(long mallId, XYTGHGiftCouponSetting setting, List<XYTGHGiftCouponAuditSetting> list)
        {

            var settings = await CouponBusiness.GetListBySameActivityAsync(mallId, setting);

            var shopInfos = list.ToDictionary(o => o.CardVoucherRuleNo, o => o.ShopInfos == null ? new Dictionary<long, XYTGHGiftCouponAuditShopInfo>() : o.ShopInfos.ToDictionary(p => p.ShopID, p => p));

            //var shopInfos2 = (from o in list
            //                  let shops = o.ShopInfos
            //                  from s in shops
            //                  select new
            //                  {
            //                      s.ShopID,
            //                      o.CardVoucherRuleID,
            //                      o.CardVoucherRuleNo,
            //                      o.CouponName,
            //                      s.Cost,
            //                      s.Discount,
            //                      s.DiscountedPrice,
            //                      TotalAmount = s.Discount == 0 ? s.Cost - s.DiscountedPrice : s.Cost * s.Discount
            //                  }).OrderBy(o => o.ShopID);


            var coupons = await CouponBusiness.GetXYTGHGiftCouponRecordList(mallId, settings.Select(o => o.ID));

            //<ShopID,<CVRNo,Model>>
            var reportDic = new Dictionary<long, Dictionary<string, XYTGHGiftCouponAuditModel>>();

            foreach (var coupon in coupons)
            {
                if (shopInfos.ContainsKey(coupon.CardVoucherRuleNo))
                {
                    if (shopInfos[coupon.CardVoucherRuleNo].ContainsKey(coupon.UseShopID))
                    {
                        var shop = shopInfos[coupon.CardVoucherRuleNo][coupon.UseShopID];
                        //存入dic
                        if (!reportDic.ContainsKey(coupon.UseShopID))
                        {
                            reportDic.Add(coupon.UseShopID, new Dictionary<string, XYTGHGiftCouponAuditModel>());
                        }

                        var _model = new XYTGHGiftCouponAuditModel()
                        {
                            CardVoucherRuleID = coupon.CardVoucherRuleID,
                            CouponName = coupon.CouponName,
                            ShopID = coupon.UseShopID,
                            ShopName = coupon.UseShop,
                            Count = 1,
                            Cost = shop.Cost,
                            Discount = shop.Discount,
                            DiscountedPrice = shop.DiscountedPrice,
                        };

                        if (!reportDic[coupon.UseShopID].ContainsKey(coupon.CardVoucherRuleNo))
                        {
                            reportDic[coupon.UseShopID].Add(coupon.CardVoucherRuleNo, _model);
                        }
                        else
                        {
                            reportDic[coupon.UseShopID][coupon.CardVoucherRuleNo].Count++;
                        }

                    }
                }
            }
            if (reportDic.Count > 0)
            {
                return reportDic.Values.Select(o => o.Values.OrderBy(p => p.ShopID).ToList()).ToList();
            }
            return new List<List<XYTGHGiftCouponAuditModel>>();
        }

        #endregion


        #region 新城吾悦
        //迁移到Report/WYRepoer.cs中
        #endregion

        #region 云泰集团
        public async Task<ActionResult> YTReport()
        {
            return View();
        }

        public async Task<ActionResult> YTReportExport(string type, DateTime startTime, DateTime endTime)
        {
            //startTime = startTime.AddDays(-1);
            //endTime = endTime.AddDays(-1);
            endTime = endTime.AddDays(1).AddMilliseconds(-1);
            long exMallID = 10863L;
#if DEBUG
            exMallID = 10008;
#endif
            var mallListConfig = await MallExtentionConfigBusiness.GetMallExtentionConfig(exMallID, "YT_PosGetMallcard");
            if (mallListConfig == null)
            {
                return Json(new { code = "error", message = "未配置商场对应信息" }, JsonRequestBehavior.AllowGet);
            }
            var configMallsRes = JsonConvert.DeserializeObject<Dictionary<string, long>>(mallListConfig.ConfigValue);

            var mallInfoList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mall.Service.ContractModel.GetMallListRequest()
            {
                MallIDList = configMallsRes.Values.ToList(),
                PageSize = 500
            });
            if (mallInfoList.Code != 1)
            {
                return null;
            }
            var mallInfoDic = mallInfoList.Data.ToDictionary(o => o.MallID);
            var mallList = configMallsRes.ToDictionary(o => o.Key, o => mallInfoDic.ContainsKey(o.Value) ? mallInfoDic[o.Value] : new Mall.Service.ContractModel.MallInfoModel() { MallID = o.Value, MallName = o.Key });
            //var mallList2 = configMallsRes.ToDictionary(o => o.Key, o => mallInfoDic.ContainsKey(o.Value) ? mallInfoDic[o.Value] : new Mall.Service.ContractModel.MallInfoModel() { MallID = o.Value, MallName = o.Key.TrimEnd(new[] {'银','泰','城' }) });
            switch (type)
            {
                case "activity":
                    return await YTActivityExport(mallList, startTime, endTime);
                case "privilege":
                    return await YTPrivilegeExport(mallList, startTime, endTime);
                case "shop":
                    return await YTShopExport(mallList, startTime, endTime);
                case "operation":
                    return await YTOperationExport(mallList, startTime, endTime);

            }
            return View();
        }

        #region 活动
        [HttpPost]
        public async Task<ActionResult> YTActivityExport(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {

            var datas = await YTActivitieData(mallList, startTime, endTime);

            //输出为Excel
            var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
            var sheet = workbook.CreateSheet();

            int rowIndex = 0;

            var headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("数据类型");
            headerRow.CreateCell(1).SetCellValue("数据类型名称");
            headerRow.CreateCell(2).SetCellValue("项目编号");
            headerRow.CreateCell(3).SetCellValue("项目");
            headerRow.CreateCell(4).SetCellValue("日期");
            headerRow.CreateCell(5).SetCellValue("会员活动数");
            headerRow.CreateCell(6).SetCellValue("其中SP数");
            headerRow.CreateCell(7).SetCellValue("其中PR数");
            rowIndex++;

            headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("DATETYPE");
            headerRow.CreateCell(1).SetCellValue("");
            headerRow.CreateCell(2).SetCellValue("STORE_NO");
            headerRow.CreateCell(3).SetCellValue("STORENAME");
            headerRow.CreateCell(4).SetCellValue("VIPDATE");
            headerRow.CreateCell(5).SetCellValue("TOTAL");
            headerRow.CreateCell(6).SetCellValue("SP");
            headerRow.CreateCell(7).SetCellValue("PR");

            foreach (var item in datas)
            {
                rowIndex++;
                var row = sheet.CreateRow(rowIndex);
                row.CreateCell(0).SetCellValue(item.Type + "");
                row.CreateCell(1).SetCellValue(item.TypeName);
                row.CreateCell(2).SetCellValue(item.Store_No);
                row.CreateCell(3).SetCellValue(item.MallName);
                row.CreateCell(4).SetCellValue(item.Date);
                row.CreateCell(5).SetCellValue(item.Total);
            }

            using (var memoryStream = new System.IO.MemoryStream())
            {
                workbook.Write(memoryStream);
                sheet = null;
                workbook = null;
                var fileName = string.Format("会员数据-活动 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<IEnumerable<YTActivityReportModel>> YTActivitieData(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {
            //报表显示日期
            string reportDate = startTime.ToString("yyyy-MM-dd");

            var storeMallDic = mallList.ToDictionary(o => o.Value.MallID, o => new { StoreNo = o.Key, o.Value.MallName });

            //数据结构Dictionary<日期,Dictionary<MallID,Model>>
            var dayDatas = new Dictionary<long, YTActivityReportModel>();
            var weekDatas = new Dictionary<long, YTActivityReportModel>();
            var monthDatas = new Dictionary<long, YTActivityReportModel>();
            var TotalDatas = new Dictionary<long, YTActivityReportModel>();
            foreach (var mall in mallList)
            {
                var activityRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(new Promotion.Service.ContractModel.PromotionListRequest()
                {
                    MallID = mall.Value.MallID,
                    SortField = 3,//ID倒序
                    UsedForType = Mall.Enum.PromotionUsedForType.Activity,
                    PageSize = 99999
                });
                if (activityRes.Code != 1 || activityRes.Data == null || activityRes.Data.Count == 0)
                {
                    continue;
                }
                //获得周一
                var weekStartTime = startTime.AddDays(startTime.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)startTime.DayOfWeek);
                //获得每月1号
                var monthStartTime = new DateTime(startTime.Year, startTime.Month, 1);
                foreach (var activity in activityRes.Data)
                {
                    //活动时间与选择时间有重叠即为目标对象
                    if (startTime <= activity.EndTime && endTime >= activity.StartTime && activity.State == 1)
                    {
                        //日数据
                        if (!dayDatas.ContainsKey(mall.Value.MallID))
                        {
                            dayDatas.Add(mall.Value.MallID, new YTActivityReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 1 });
                        }
                        dayDatas[mall.Value.MallID].Total++;
                    }
                    if (weekStartTime <= activity.EndTime && endTime >= activity.StartTime)
                    {
                        //周数据
                        if (!weekDatas.ContainsKey(mall.Value.MallID))
                        {
                            weekDatas.Add(mall.Value.MallID, new YTActivityReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 2 });
                        }
                        weekDatas[mall.Value.MallID].Total++;
                    }
                    if (monthStartTime <= activity.EndTime && endTime >= activity.StartTime)
                    {
                        //月数据
                        if (!monthDatas.ContainsKey(mall.Value.MallID))
                        {
                            monthDatas.Add(mall.Value.MallID, new YTActivityReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 3 });
                        }
                        monthDatas[mall.Value.MallID].Total++;
                    }
                    if (!TotalDatas.ContainsKey(mall.Value.MallID))
                    {
                        TotalDatas.Add(mall.Value.MallID, new YTActivityReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 4 });
                    }
                    TotalDatas[mall.Value.MallID].Total++;
                }


            }

            #region 处理无数据商场
            foreach (var item in storeMallDic)
            {
                if (!dayDatas.ContainsKey(item.Key))
                {
                    dayDatas.Add(item.Key, new YTActivityReportModel()
                    {
                        Type = 1,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallName = item.Value.MallName
                    });
                }
                if (!weekDatas.ContainsKey(item.Key))
                {
                    weekDatas.Add(item.Key, new YTActivityReportModel()
                    {
                        Type = 2,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallName = item.Value.MallName
                    });
                }
                if (!monthDatas.ContainsKey(item.Key))
                {
                    monthDatas.Add(item.Key, new YTActivityReportModel()
                    {
                        Type = 3,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallName = item.Value.MallName
                    });
                }
                if (!TotalDatas.ContainsKey(item.Key))
                {
                    TotalDatas.Add(item.Key, new YTActivityReportModel()
                    {
                        Type = 4,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallName = item.Value.MallName
                    });
                }
            }
            #endregion

            var result = dayDatas.Values.OrderBy(o => o.MallID).ToList();
            result = result.Concat(weekDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            result = result.Concat(monthDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            result = result.Concat(TotalDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            return result;
        }
        #endregion

        #region 权益
        [HttpPost]
        public async Task<ActionResult> YTPrivilegeExport(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {
            var datas = await YTPrivilegeData(mallList, startTime, endTime);

            //输出为Excel
            var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
            var sheet = workbook.CreateSheet();

            int rowIndex = 0;

            var headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("数据类型");
            headerRow.CreateCell(1).SetCellValue("数据类型名称");
            headerRow.CreateCell(2).SetCellValue("项目编号");
            headerRow.CreateCell(3).SetCellValue("项目");
            headerRow.CreateCell(4).SetCellValue("日期");
            headerRow.CreateCell(5).SetCellValue("会员类型");
            headerRow.CreateCell(6).SetCellValue("会员类型名称");
            headerRow.CreateCell(7).SetCellValue("权益数量");
            rowIndex++;

            headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("DATETYPE");
            headerRow.CreateCell(1).SetCellValue("");
            headerRow.CreateCell(2).SetCellValue("STORE_NO");
            headerRow.CreateCell(3).SetCellValue("STORENAME");
            headerRow.CreateCell(4).SetCellValue("VIPDATE");
            headerRow.CreateCell(5).SetCellValue("VIPTYPE");
            headerRow.CreateCell(6).SetCellValue("");
            headerRow.CreateCell(7).SetCellValue("COUNT");

            foreach (var item in datas)
            {
                rowIndex++;
                var row = sheet.CreateRow(rowIndex);
                row.CreateCell(0).SetCellValue(item.Type + "");
                row.CreateCell(1).SetCellValue(item.TypeName);
                row.CreateCell(2).SetCellValue(item.Store_No);
                row.CreateCell(3).SetCellValue(item.MallName.TrimEnd(new[] { '银', '泰', '城' }));
                row.CreateCell(4).SetCellValue(item.Date);
                row.CreateCell(5).SetCellValue(item.VIPType + "");
                row.CreateCell(6).SetCellValue(item.VIPTypeName);
                row.CreateCell(7).SetCellValue(item.Count);
            }

            using (var memoryStream = new System.IO.MemoryStream())
            {
                workbook.Write(memoryStream);
                sheet = null;
                workbook = null;
                var fileName = string.Format("会员数据-权益 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }
        public async Task<IEnumerable<YTPrivilegeReportModel>> YTPrivilegeData(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {
            string reportDate = startTime.ToString("yyyy-MM-dd");

            var storeMallDic = mallList.ToDictionary(o => o.Value.MallID, o => new { StoreNo = o.Key, o.Value.MallName });

            var datas = new List<YTPrivilegeReportModel>();
            var weekDatas = new Dictionary<long, YTPrivilegeReportModel>();
            var monthDatas = new Dictionary<long, YTPrivilegeReportModel>();
            var TotalDatas = new Dictionary<long, YTPrivilegeReportModel>();
            foreach (var mall in mallList)
            {
                List<Entity.MemberQuest.MemberPlusPrivilege> plusPrivileges = new List<Entity.MemberQuest.MemberPlusPrivilege>();

                var exConfig = await MallExtentionConfigBusiness.GetMallExtentionConfig(mall.Value.MallID, "YT_Report_MemberPrivilege");

                if (exConfig != null)
                {


                    var exConfigValue = exConfig.ConfigValue.Split(',');

                    var a = new { m = 0, e = "", d = new { l = new List<object>() } };
                    var normalRes = await MallcooAPI(Config.ContentService + "Article/GetList", $"{{\"MallID\":{mall.Value.MallID},\"CID\":{exConfigValue[0]},\"SCID\":{exConfigValue[1]},\"showArt\":1,\"PS\":1000}}", a);
                    if (normalRes.m == 1)
                    {
                        datas.Add(new YTPrivilegeReportModel()
                        {
                            MallID = mall.Value.MallID,
                            MallName = mall.Value.MallName,
                            Store_No = mall.Key,
                            Date = reportDate,
                            Type = 1,
                            VIPType = 1,
                            Count = normalRes.d.l.Count,
                        });
                        datas.Add(new YTPrivilegeReportModel()
                        {
                            MallID = mall.Value.MallID,
                            MallName = mall.Value.MallName,
                            Store_No = mall.Key,
                            Date = reportDate,
                            Type = 2,
                            VIPType = 1,
                            Count = normalRes.d.l.Count,
                        });
                        datas.Add(new YTPrivilegeReportModel()
                        {
                            MallID = mall.Value.MallID,
                            MallName = mall.Value.MallName,
                            Store_No = mall.Key,
                            Date = reportDate,
                            Type = 3,
                            VIPType = 1,
                            Count = normalRes.d.l.Count,
                        });
                        datas.Add(new YTPrivilegeReportModel()
                        {
                            MallID = mall.Value.MallID,
                            MallName = mall.Value.MallName,
                            Store_No = mall.Key,
                            Date = reportDate,
                            Type = 4,
                            VIPType = 1,
                            Count = normalRes.d.l.Count,
                        });
                    }

                    //var plusRes = await MallcooAPI(Config.ContentService + "Article/GetList", $"{{\"MallID\":{mall.Value.MallID},\"CID\":{exConfigValue[0]},\"SCID\":{exConfigValue[2]},\"showArt\":1,\"PS\":1000}}", a);

                    //从数据库读取付费会员权益
                    plusPrivileges = (await MemberProBusiness.GetPrivilegeList(mall.Value.MallID)) ?? new List<Entity.MemberQuest.MemberPlusPrivilege>();

                }
                else
                {
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        MallID = mall.Value.MallID,
                        MallName = mall.Value.MallName,
                        Store_No = mall.Key,
                        Date = reportDate,
                        Type = 1,
                        VIPType = 1,
                        Count = 0,
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        MallID = mall.Value.MallID,
                        MallName = mall.Value.MallName,
                        Store_No = mall.Key,
                        Date = reportDate,
                        Type = 2,
                        VIPType = 1,
                        Count = 0,
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        MallID = mall.Value.MallID,
                        MallName = mall.Value.MallName,
                        Store_No = mall.Key,
                        Date = reportDate,
                        Type = 3,
                        VIPType = 1,
                        Count = 0,
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        MallID = mall.Value.MallID,
                        MallName = mall.Value.MallName,
                        Store_No = mall.Key,
                        Date = reportDate,
                        Type = 4,
                        VIPType = 1,
                        Count = 0,
                    });
                }


                datas.Add(new YTPrivilegeReportModel()
                {
                    MallID = mall.Value.MallID,
                    MallName = mall.Value.MallName,
                    Store_No = mall.Key,
                    Date = reportDate,
                    Type = 1,
                    VIPType = 2,
                    Count = plusPrivileges.Count,
                });
                datas.Add(new YTPrivilegeReportModel()
                {
                    MallID = mall.Value.MallID,
                    MallName = mall.Value.MallName,
                    Store_No = mall.Key,
                    Date = reportDate,
                    Type = 2,
                    VIPType = 2,
                    Count = plusPrivileges.Count,
                });
                datas.Add(new YTPrivilegeReportModel()
                {
                    MallID = mall.Value.MallID,
                    MallName = mall.Value.MallName,
                    Store_No = mall.Key,
                    Date = reportDate,
                    Type = 3,
                    VIPType = 2,
                    Count = plusPrivileges.Count,
                });
                datas.Add(new YTPrivilegeReportModel()
                {
                    MallID = mall.Value.MallID,
                    MallName = mall.Value.MallName,
                    Store_No = mall.Key,
                    Date = reportDate,
                    Type = 4,
                    VIPType = 2,
                    Count = plusPrivileges.Count,
                });


            }

            #region 处理无数据商场
            foreach (var item in storeMallDic)
            {
                if (!datas.Exists(o => o.MallID == item.Key))
                {
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 1,
                        VIPType = 1,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 2,
                        VIPType = 1,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 3,
                        VIPType = 1,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 4,
                        VIPType = 1,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 1,
                        VIPType = 2,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 2,
                        VIPType = 2,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 3,
                        VIPType = 2,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                    datas.Add(new YTPrivilegeReportModel()
                    {
                        Type = 4,
                        VIPType = 2,
                        Date = reportDate,
                        Store_No = item.Value.StoreNo,
                        MallID = item.Key,
                        MallName = item.Value.MallName
                    });
                }
            }
            #endregion

            return datas.OrderBy(o => o.VIPType).ThenBy(o => o.Type).ThenBy(o => o.MallID);

        }
        #endregion

        #region 商户
        public async Task<ActionResult> YTShopExport(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {
            var datas = await YTShopData(mallList, startTime, endTime);

            //输出为Excel
            var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
            var sheet = workbook.CreateSheet();

            int rowIndex = 0;

            var headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("数据类型");
            headerRow.CreateCell(1).SetCellValue("数据类型名称");
            headerRow.CreateCell(2).SetCellValue("项目编号");
            headerRow.CreateCell(3).SetCellValue("项目");
            headerRow.CreateCell(4).SetCellValue("日期");
            headerRow.CreateCell(5).SetCellValue("优惠商户数");
            headerRow.CreateCell(6).SetCellValue("总商户数");
            rowIndex++;

            headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("DATETYPE");
            headerRow.CreateCell(1).SetCellValue("");
            headerRow.CreateCell(2).SetCellValue("STORE_NO");
            headerRow.CreateCell(3).SetCellValue("STORENAME");
            headerRow.CreateCell(4).SetCellValue("VIPDATE");
            headerRow.CreateCell(5).SetCellValue("COUNT");
            headerRow.CreateCell(6).SetCellValue("COUNT_TOTAL");

            foreach (var item in datas)
            {
                rowIndex++;
                var row = sheet.CreateRow(rowIndex);
                row.CreateCell(0).SetCellValue(item.Type + "");
                row.CreateCell(1).SetCellValue(item.TypeName);
                row.CreateCell(2).SetCellValue(item.Store_No);
                row.CreateCell(3).SetCellValue(item.MallName.TrimEnd(new[] { '银', '泰', '城' }));
                row.CreateCell(4).SetCellValue(item.Date);
                row.CreateCell(5).SetCellValue(item.Count);
                row.CreateCell(6).SetCellValue(item.Count_Total);
            }

            using (var memoryStream = new System.IO.MemoryStream())
            {
                workbook.Write(memoryStream);
                sheet = null;
                workbook = null;
                var fileName = string.Format("会员数据-商户 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }
        public async Task<IEnumerable<YTShopReportModel>> YTShopData(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {
            string reportDate = startTime.ToString("yyyy-MM-dd");
            //数据结构Dictionary<日期,Dictionary<MallID,Model>>
            var dayDatas = new Dictionary<long, YTShopReportModel>();
            var weekDatas = new Dictionary<long, YTShopReportModel>();
            var monthDatas = new Dictionary<long, YTShopReportModel>();
            var TotalDatas = new Dictionary<long, YTShopReportModel>();
            foreach (var mall in mallList)
            {
                var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest()
                {
                    MallID = mall.Value.MallID
                });
                if (shopListRes.Code != 1 || shopListRes.Data == null || shopListRes.Data.Count == 0)
                {
                    continue;
                }

                var promotionListRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(new Promotion.Service.ContractModel.PromotionListRequest()
                {
                    MallID = mall.Value.MallID,
                    SortField = 3,//ID倒序
                    UsedForType = Mall.Enum.PromotionUsedForType.Promotion,
                    PageSize = 99999,
                });
                //获得周一
                var weekStartTime = startTime.AddDays(startTime.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)startTime.DayOfWeek);
                //获得每月1号
                var monthStartTime = new DateTime(startTime.Year, startTime.Month, 1);
                foreach (var shop in shopListRes.Data)
                {
                    //创建时间与选择时间有重叠即为目标对象
                    //日数据
                    if (!dayDatas.ContainsKey(mall.Value.MallID))
                    {
                        dayDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 1 });
                    }
                    dayDatas[mall.Value.MallID].Count_Total++;
                    //周数据
                    if (!weekDatas.ContainsKey(mall.Value.MallID))
                    {
                        weekDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 2 });
                    }
                    weekDatas[mall.Value.MallID].Count_Total++;
                    //月数据
                    if (!monthDatas.ContainsKey(mall.Value.MallID))
                    {
                        monthDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 3 });
                    }
                    monthDatas[mall.Value.MallID].Count_Total++;
                    if (!TotalDatas.ContainsKey(mall.Value.MallID))
                    {
                        TotalDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 4 });
                    }
                    TotalDatas[mall.Value.MallID].Count_Total++;

                }

                foreach (var activity in promotionListRes.Data)
                {
                    //优惠时间与选择时间有重叠即为目标对象
                    if (startTime <= activity.EndTime && endTime >= activity.StartTime)
                    {
                        //日数据
                        if (!dayDatas.ContainsKey(mall.Value.MallID))
                        {
                            dayDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 1 });
                        }
                        dayDatas[mall.Value.MallID].Count++;
                    }
                    if (weekStartTime <= activity.EndTime && endTime >= activity.StartTime)
                    {
                        //周数据
                        if (!weekDatas.ContainsKey(mall.Value.MallID))
                        {
                            weekDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 2 });
                        }
                        weekDatas[mall.Value.MallID].Count++;
                    }
                    if (monthStartTime <= activity.EndTime && endTime >= activity.StartTime)
                    {
                        //月数据
                        if (!monthDatas.ContainsKey(mall.Value.MallID))
                        {
                            monthDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 3 });
                        }
                        monthDatas[mall.Value.MallID].Count++;
                    }
                    if (!TotalDatas.ContainsKey(mall.Value.MallID))
                    {
                        TotalDatas.Add(mall.Value.MallID, new YTShopReportModel() { MallID = mall.Value.MallID, Date = reportDate, Store_No = mall.Key, MallName = mall.Value.MallName, Type = 4 });
                    }
                    TotalDatas[mall.Value.MallID].Count++;
                }

            }

            var result = dayDatas.Values.OrderBy(o => o.MallID).ToList();
            result = result.Concat(weekDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            result = result.Concat(monthDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            result = result.Concat(TotalDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            return result;
        }
        #endregion

        #region 营运
        public async Task<ActionResult> YTOperationExport(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {
            var datas = await YTOperationData(mallList, startTime, endTime);

            //输出为Excel
            var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
            var sheet = workbook.CreateSheet();

            int rowIndex = 0;
            var headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("数据类型");
            headerRow.CreateCell(1).SetCellValue("数据类型名称");
            headerRow.CreateCell(2).SetCellValue("项目编号");
            headerRow.CreateCell(3).SetCellValue("项目");
            headerRow.CreateCell(4).SetCellValue("日期");
            headerRow.CreateCell(5).SetCellValue("会员类型");
            headerRow.CreateCell(6).SetCellValue("会员类型名称");
            headerRow.CreateCell(7).SetCellValue("会员累计数量");
            headerRow.CreateCell(8).SetCellValue("会员新增");
            headerRow.CreateCell(9).SetCellValue("会员新增指标");
            headerRow.CreateCell(10).SetCellValue("活跃会员数");
            headerRow.CreateCell(11).SetCellValue("客单价");
            headerRow.CreateCell(12).SetCellValue("会员消费笔数");
            headerRow.CreateCell(13).SetCellValue("总消费笔数");
            headerRow.CreateCell(14).SetCellValue("会员消费额");
            headerRow.CreateCell(15).SetCellValue("总消费额");
            headerRow.CreateCell(16).SetCellValue("消费会员数");

            rowIndex++;

            headerRow = sheet.CreateRow(rowIndex);
            headerRow.CreateCell(0).SetCellValue("DATETYPE");
            headerRow.CreateCell(1).SetCellValue("");
            headerRow.CreateCell(2).SetCellValue("STORE_NO");
            headerRow.CreateCell(3).SetCellValue("STORENAME");
            headerRow.CreateCell(4).SetCellValue("VIPDATE");
            headerRow.CreateCell(5).SetCellValue("VIPTYPE");
            headerRow.CreateCell(6).SetCellValue("");
            headerRow.CreateCell(7).SetCellValue("VIP_TOTAL");
            headerRow.CreateCell(8).SetCellValue("VIP_ADD");
            headerRow.CreateCell(9).SetCellValue("VIP_ADD_TARGET");
            headerRow.CreateCell(10).SetCellValue("VIP_ACTIVE");
            headerRow.CreateCell(11).SetCellValue("");
            headerRow.CreateCell(12).SetCellValue("COUNT_VIP");
            headerRow.CreateCell(13).SetCellValue("COUNT_TOTAL");
            headerRow.CreateCell(14).SetCellValue("AMOUNT_VIP");
            headerRow.CreateCell(15).SetCellValue("AMOUNT_TOTAL");
            headerRow.CreateCell(16).SetCellValue("AMOUNT_VIP_COUNT");

            foreach (var item in datas)
            {
                rowIndex++;
                var row = sheet.CreateRow(rowIndex);
                row.CreateCell(0).SetCellValue(item.Type + "");
                row.CreateCell(1).SetCellValue(item.TypeName);
                row.CreateCell(2).SetCellValue(item.Store_No);
                row.CreateCell(3).SetCellValue(item.MallName.TrimEnd(new[] { '银', '泰', '城' }));
                row.CreateCell(4).SetCellValue(item.Date);
                row.CreateCell(5).SetCellValue(item.VIPType + "");
                row.CreateCell(6).SetCellValue(item.VIPTypeName);

                //row.CreateCell(7).SetCellValue(item.VIP_TOTAL.ToString("N0"));
                //row.CreateCell(8).SetCellValue(item.VIP_ADD.ToString("N0"));
                //row.CreateCell(9).SetCellValue(item.VIP_ADD_TARGET.ToString("N0"));
                //row.CreateCell(10).SetCellValue(item.VIP_ACTIVE.ToString("N0"));
                //row.CreateCell(11).SetCellValue(item.MemberPrice.ToString("N2"));
                //row.CreateCell(12).SetCellValue(item.COUNT_VIP.ToString("N0"));
                //row.CreateCell(13).SetCellValue(item.COUNT_TOTAL.ToString("N0"));
                //row.CreateCell(14).SetCellValue(item.AMOUNT_VIP.ToString("N2"));
                //row.CreateCell(15).SetCellValue(item.AMOUNT_TOTAL.ToString("N2"));
                //row.CreateCell(16).SetCellValue(item.AMOUNT_VIP_COUNT.ToString("N0"));

                row.CreateCell(7).SetCellValue(item.VIP_TOTAL);
                row.CreateCell(8).SetCellValue(item.VIP_ADD);
                row.CreateCell(9).SetCellValue(item.VIP_ADD_TARGET);
                row.CreateCell(10).SetCellValue(item.VIP_ACTIVE);
                row.CreateCell(11).SetCellValue(item.MemberPrice.ToString("F2"));
                row.CreateCell(12).SetCellValue(item.COUNT_VIP);
                row.CreateCell(13).SetCellValue(item.COUNT_TOTAL);
                row.CreateCell(14).SetCellValue(item.AMOUNT_VIP.ToString("F2"));
                row.CreateCell(15).SetCellValue(item.AMOUNT_TOTAL.ToString("F2"));
                row.CreateCell(16).SetCellValue(item.AMOUNT_VIP_COUNT);
            }

            using (var memoryStream = new System.IO.MemoryStream())
            {
                workbook.Write(memoryStream);
                sheet = null;
                workbook = null;
                var fileName = string.Format("会员数据-营运 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
            }
        }
        public async Task<IEnumerable<YTOperationReportModel>> YTOperationData(Dictionary<string, Mall.Service.ContractModel.MallInfoModel> mallList, DateTime startTime, DateTime endTime)
        {
            var existMall = mallList.Values.ToDictionary(o => o.MallName);
            long configMallID = 10863L;
#if DEBUG
            configMallID = 10009L;
#endif
            string reportDate = startTime.ToString("yyyy-MM-dd");
            //数据结构Dictionary<MallName,Model>
            var dayDatas = new Dictionary<string, YTOperationReportModel>();
            var weekDatas = new Dictionary<string, YTOperationReportModel>();
            var monthDatas = new Dictionary<string, YTOperationReportModel>();
            var TotalDatas = new Dictionary<string, YTOperationReportModel>();


            //获得周一
            var weekStartTime = startTime.AddDays(startTime.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)startTime.DayOfWeek);
            var weekStartDate = weekStartTime.ToString("yyyy-MM-dd");
            //获得每月1号
            var monthStartTime = new DateTime(startTime.Year, startTime.Month, 1);
            var monthStartDate = monthStartTime.ToString("yyyy-MM-dd");

            var requestStartTime = monthStartTime < weekStartTime ? monthStartTime : weekStartTime;

            var storeMallDic = mallList.ToDictionary(o => o.Value.MallName, o => o.Key);

            var startDate = startTime.ToString("yyyy-MM-dd");
            var endDate = endTime.ToString("yyyy-MM-dd");

            #region 普通会员

            //获取bi数据
            #region 获取bi数据
            var tasks = new List<Task>();
            //会员总数
            //获取BI接口配置
            //var biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "MemberTotal");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【MemberTotal】");
            //}
            var biMemberTotal = BIBusiness.BIAPI_New<YTMemberTotalItemModel>(configMallID, "MemberTotal", "2010-01-01", endDate);
            //var biMemberTotal = BIBusiness.BIAPI_New<YTMemberTotalItemModel, YTMemberTotalRequest>(new YTMemberTotalRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = "2010-01-01",
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            tasks.Add(biMemberTotal);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "MemberNew");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【MemberNew】");
            //}
            //var biMemberNew = BIBusiness.BIAPI_New<YTMemberNewItemModel, YTMemberNewRequest>(new YTMemberNewRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = startDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biMemberNew = BIBusiness.BIAPI_New<YTMemberNewItemModel>(configMallID, "MemberNew", startDate, endDate);
            tasks.Add(biMemberNew);
            //var biMemberNewWeek = BIBusiness.BIAPI_New<YTMemberNewItemModel, YTMemberNewRequest>(new YTMemberNewRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = weekStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biMemberNewWeek = BIBusiness.BIAPI_New<YTMemberNewItemModel>(configMallID, "MemberNew", weekStartDate, endDate);
            tasks.Add(biMemberNewWeek);
            //var biMemberNewMonth = BIBusiness.BIAPI_New<YTMemberNewItemModel, YTMemberNewRequest>(new YTMemberNewRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = monthStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biMemberNewMonth = BIBusiness.BIAPI_New<YTMemberNewItemModel>(configMallID, "MemberNew", monthStartDate, endDate);
            tasks.Add(biMemberNewMonth);


            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ActiveMember");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【ActiveMember】");
            //}
            //var biActiveMember = BIBusiness.BIAPI_New<YTActiveMemberItemModel, YTActiveMemberRequest>(new YTActiveMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = startDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActiveMember = BIBusiness.BIAPI_New<YTActiveMemberItemModel>(configMallID, "ActiveMember", startDate, endDate);
            tasks.Add(biActiveMember);

            //var biActiveMemberWeek = BIBusiness.BIAPI_New<YTActiveMemberItemModel, YTActiveMemberRequest>(new YTActiveMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = weekStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActiveMemberWeek = BIBusiness.BIAPI_New<YTActiveMemberItemModel>(configMallID, "ActiveMember", weekStartDate, endDate);
            tasks.Add(biActiveMemberWeek);

            //var biActiveMemberMonth = BIBusiness.BIAPI_New<YTActiveMemberItemModel, YTActiveMemberRequest>(new YTActiveMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = monthStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActiveMemberMonth = BIBusiness.BIAPI_New<YTActiveMemberItemModel>(configMallID, "ActiveMember", monthStartDate, endDate);
            tasks.Add(biActiveMemberMonth);


            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ActiveMemberTotal");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【ActiveMemberTotal】");
            //}
            //var biActiveMemberTotal = BIBusiness.BIAPI_New<YTActiveMemberItemModel, YTActiveMemberRequest>(new YTActiveMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = "2010-01-01",
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActiveMemberTotal = BIBusiness.BIAPI_New<YTActiveMemberItemModel>(configMallID, "ActiveMemberTotal", "2010-01-01", endDate);
            tasks.Add(biActiveMemberTotal);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "MemberConsume");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【MemberConsume】");
            //}
            //var biMemberConsume = BIBusiness.BIAPI_New<YTMemberConsumeItemModel, YTMemberConsumeRequest>(new YTMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = startDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biMemberConsume = BIBusiness.BIAPI_New<YTMemberConsumeItemModel>(configMallID, "MemberConsume", startDate, endDate);
            tasks.Add(biMemberConsume);
            //var biMemberConsumeWeek = BIBusiness.BIAPI_New<YTMemberConsumeItemModel, YTMemberConsumeRequest>(new YTMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = weekStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biMemberConsumeWeek = BIBusiness.BIAPI_New<YTMemberConsumeItemModel>(configMallID, "MemberConsume", weekStartDate, endDate);
            tasks.Add(biMemberConsumeWeek);
            //var biMemberConsumeMonth = BIBusiness.BIAPI_New<YTMemberConsumeItemModel, YTMemberConsumeRequest>(new YTMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = monthStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biMemberConsumeMonth = BIBusiness.BIAPI_New<YTMemberConsumeItemModel>(configMallID, "MemberConsume", monthStartDate, endDate);
            tasks.Add(biMemberConsumeMonth);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "MemberConsumeTotal");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【MemberConsumeTotal】");
            //}
            //var biMemberConsumeTotal = BIBusiness.BIAPI_New<YTMemberConsumeItemModel, YTMemberConsumeRequest>(new YTMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = "2010-01-01",
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biMemberConsumeTotal = BIBusiness.BIAPI_New<YTMemberConsumeItemModel>(configMallID, "MemberConsumeTotal", "2010-01-01", endDate);
            tasks.Add(biMemberConsumeTotal);

            await Task.WhenAll(tasks.ToArray());

            #endregion

            #region 处理BI数据
            //会员总数
            if (biMemberTotal.Result.Count > 0)
            {
                foreach (var item in biMemberTotal.Result)
                {

                    if (!dayDatas.ContainsKey(item._card_source_dim))
                    {
                        dayDatas.Add(item._card_source_dim, new YTOperationReportModel() { VIPType = 1, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._card_source_dim) ? storeMallDic[item._card_source_dim] : "", MallName = item._card_source_dim });

                        existMall.Remove(item._card_source_dim);
                    }
                    dayDatas[item._card_source_dim].VIP_TOTAL = item.distinct_totalcount_25013;

                    if (!weekDatas.ContainsKey(item._card_source_dim))
                    {
                        weekDatas.Add(item._card_source_dim, new YTOperationReportModel() { VIPType = 1, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._card_source_dim) ? storeMallDic[item._card_source_dim] : "", MallName = item._card_source_dim });
                    }
                    weekDatas[item._card_source_dim].VIP_TOTAL = item.distinct_totalcount_25013;

                    if (!monthDatas.ContainsKey(item._card_source_dim))
                    {
                        monthDatas.Add(item._card_source_dim, new YTOperationReportModel() { VIPType = 1, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._card_source_dim) ? storeMallDic[item._card_source_dim] : "", MallName = item._card_source_dim });
                    }
                    monthDatas[item._card_source_dim].VIP_TOTAL = item.distinct_totalcount_25013;

                    if (!TotalDatas.ContainsKey(item._card_source_dim))
                    {
                        TotalDatas.Add(item._card_source_dim, new YTOperationReportModel() { VIPType = 1, Type = 4, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._card_source_dim) ? storeMallDic[item._card_source_dim] : "", MallName = item._card_source_dim });
                    }
                    TotalDatas[item._card_source_dim].VIP_TOTAL = item.distinct_totalcount_25013;
                    TotalDatas[item._card_source_dim].VIP_ADD = item.distinct_totalcount_25013;
                }
            }
            foreach (var item in existMall)
            {
                dayDatas.Add(item.Key, new YTOperationReportModel() { VIPType = 1, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.Key) ? storeMallDic[item.Key] : "", MallName = item.Key });
            }
            //新增会员数
            if (biMemberNew.Result.Count > 0)
            {
                foreach (var item in biMemberNew.Result)
                {
                    if (!dayDatas.ContainsKey(item._card_source_dim))
                    {
                        dayDatas.Add(item._card_source_dim, new YTOperationReportModel() { VIPType = 1, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._card_source_dim) ? storeMallDic[item._card_source_dim] : "", MallName = item._card_source_dim });
                    }
                    dayDatas[item._card_source_dim].VIP_ADD = item.distinct_totalcount_25013;
                }
            }
            if (biMemberNewWeek.Result.Count > 0)
            {
                foreach (var item in biMemberNewWeek.Result)
                {
                    if (!weekDatas.ContainsKey(item._card_source_dim))
                    {
                        weekDatas.Add(item._card_source_dim, new YTOperationReportModel() { VIPType = 1, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._card_source_dim) ? storeMallDic[item._card_source_dim] : "", MallName = item._card_source_dim });
                    }
                    weekDatas[item._card_source_dim].VIP_ADD = item.distinct_totalcount_25013;
                }
            }
            if (biMemberNewMonth.Result.Count > 0)
            {
                foreach (var item in biMemberNewMonth.Result)
                {

                    if (!monthDatas.ContainsKey(item._card_source_dim))
                    {
                        monthDatas.Add(item._card_source_dim, new YTOperationReportModel() { VIPType = 1, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._card_source_dim) ? storeMallDic[item._card_source_dim] : "", MallName = item._card_source_dim });
                    }
                    monthDatas[item._card_source_dim].VIP_ADD = item.distinct_totalcount_25013;
                }
            }

            //活跃会员数
            if (biActiveMember.Result.Count > 0)
            {
                foreach (var item in biActiveMember.Result)
                {

                    if (!dayDatas.ContainsKey(item.mallname_dim))
                    {
                        dayDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    dayDatas[item.mallname_dim].VIP_ACTIVE = item.distinct_totalcount_13001;
                }
            }
            if (biActiveMemberWeek.Result.Count > 0)
            {
                foreach (var item in biActiveMemberWeek.Result)
                {
                    if (!weekDatas.ContainsKey(item.mallname_dim))
                    {
                        weekDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    weekDatas[item.mallname_dim].VIP_ACTIVE += item.distinct_totalcount_13001;
                }
            }
            if (biActiveMemberMonth.Result.Count > 0)
            {
                foreach (var item in biActiveMemberMonth.Result)
                {
                    if (!monthDatas.ContainsKey(item.mallname_dim))
                    {
                        monthDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    monthDatas[item.mallname_dim].VIP_ACTIVE += item.distinct_totalcount_13001;
                }
            }
            //活跃会员数
            if (biActiveMemberTotal.Result.Count > 0)
            {
                foreach (var item in biActiveMemberTotal.Result)
                {
                    if (!TotalDatas.ContainsKey(item.mallname_dim))
                    {
                        TotalDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 4, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    TotalDatas[item.mallname_dim].VIP_ACTIVE += item.distinct_totalcount_13001;
                }
            }

            //会员消费信息
            if (biMemberConsume.Result.Count > 0)
            {
                foreach (var item in biMemberConsume.Result)
                {

                    if (!dayDatas.ContainsKey(item.mallname_dim))
                    {
                        dayDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    dayDatas[item.mallname_dim].COUNT_VIP = item.totalcount_25001;
                    dayDatas[item.mallname_dim].COUNT_TOTAL = item.totalcount_25001;
                    dayDatas[item.mallname_dim].AMOUNT_VIP = item.payment_amount_sum_25001;
                    dayDatas[item.mallname_dim].AMOUNT_TOTAL = item.payment_amount_sum_25001;
                    dayDatas[item.mallname_dim].AMOUNT_VIP_COUNT = item.distinct_totalcount_25001;
                    dayDatas[item.mallname_dim].MemberPrice = item.custommeasure51_25001;
                }
            }
            if (biMemberConsumeWeek.Result.Count > 0)
            {
                foreach (var item in biMemberConsumeWeek.Result)
                {
                    if (!weekDatas.ContainsKey(item.mallname_dim))
                    {
                        weekDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    weekDatas[item.mallname_dim].COUNT_VIP += item.totalcount_25001;
                    weekDatas[item.mallname_dim].COUNT_TOTAL += item.totalcount_25001;
                    weekDatas[item.mallname_dim].AMOUNT_VIP += item.payment_amount_sum_25001;
                    weekDatas[item.mallname_dim].AMOUNT_TOTAL += item.payment_amount_sum_25001;
                    weekDatas[item.mallname_dim].AMOUNT_VIP_COUNT += item.distinct_totalcount_25001;
                    weekDatas[item.mallname_dim].MemberPrice += item.custommeasure51_25001;
                }
            }
            if (biMemberConsumeMonth.Result.Count > 0)
            {
                foreach (var item in biMemberConsumeMonth.Result)
                {
                    if (!monthDatas.ContainsKey(item.mallname_dim))
                    {
                        monthDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    monthDatas[item.mallname_dim].COUNT_VIP += item.totalcount_25001;
                    monthDatas[item.mallname_dim].COUNT_TOTAL += item.totalcount_25001;
                    monthDatas[item.mallname_dim].AMOUNT_VIP += item.payment_amount_sum_25001;
                    monthDatas[item.mallname_dim].AMOUNT_TOTAL += item.payment_amount_sum_25001;
                    monthDatas[item.mallname_dim].AMOUNT_VIP_COUNT += item.distinct_totalcount_25001;
                    monthDatas[item.mallname_dim].MemberPrice += item.custommeasure51_25001;
                }
            }
            if (biMemberConsumeTotal.Result.Count > 0)
            {
                foreach (var item in biMemberConsumeTotal.Result)
                {
                    if (!TotalDatas.ContainsKey(item.mallname_dim))
                    {
                        TotalDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 1, Type = 4, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    TotalDatas[item.mallname_dim].COUNT_VIP += item.totalcount_25001;
                    TotalDatas[item.mallname_dim].COUNT_TOTAL += item.totalcount_25001;
                    TotalDatas[item.mallname_dim].AMOUNT_VIP += item.payment_amount_sum_25001;
                    TotalDatas[item.mallname_dim].AMOUNT_TOTAL += item.payment_amount_sum_25001;
                    TotalDatas[item.mallname_dim].AMOUNT_VIP_COUNT += item.distinct_totalcount_25001;
                    TotalDatas[item.mallname_dim].MemberPrice += item.custommeasure51_25001;
                }
            }

            #region 处理无数据商场
            foreach (var item in storeMallDic)
            {
                if (!dayDatas.ContainsKey(item.Key))
                {
                    dayDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 1,
                        Type = 1,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
                if (!weekDatas.ContainsKey(item.Key))
                {
                    weekDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 1,
                        Type = 2,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
                if (!monthDatas.ContainsKey(item.Key))
                {
                    monthDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 1,
                        Type = 3,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
                if (!TotalDatas.ContainsKey(item.Key))
                {
                    TotalDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 1,
                        Type = 4,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
            }
            #endregion

            var result = dayDatas.Values.OrderBy(o => o.MallID).ToList();
            result = result.Concat(weekDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            result = result.Concat(monthDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            result = result.Concat(TotalDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            #endregion


            #endregion

            #region 付费会员
            dayDatas = new Dictionary<string, YTOperationReportModel>();
            weekDatas = new Dictionary<string, YTOperationReportModel>();
            monthDatas = new Dictionary<string, YTOperationReportModel>();
            TotalDatas = new Dictionary<string, YTOperationReportModel>();
            //获取bi数据
            #region 获取bi数据
            tasks = new List<Task>();
            //会员总数
            //获取BI接口配置
            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "PlusMemberTotal");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【PlusMemberTotal】");
            //}
            //var biPlusMemberTotal = BIBusiness.BIAPI_New<YTPlusMemberTotalItemModel, YTMemberTotalRequest>(new YTMemberTotalRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = "2010-01-01",
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberTotal = BIBusiness.BIAPI_New<YTPlusMemberTotalItemModel>(configMallID, "PlusMemberTotal", "2010-01-01", endDate);
            tasks.Add(biPlusMemberTotal);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "PlusMemberNew");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【PlusMemberNew】");
            //}
            //var biPlusMemberNew = BIBusiness.BIAPI_New<YTPlusMemberNewItemModel, YTPlusMemberNewRequest>(new YTPlusMemberNewRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = startDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberNew = BIBusiness.BIAPI_New<YTPlusMemberNewItemModel>(configMallID, "PlusMemberNew", startDate, endDate);
            tasks.Add(biPlusMemberNew);
            //var biPlusMemberNewWeek = BIBusiness.BIAPI_New<YTPlusMemberNewItemModel, YTPlusMemberNewRequest>(new YTPlusMemberNewRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = weekStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberNewWeek = BIBusiness.BIAPI_New<YTPlusMemberNewItemModel>(configMallID, "PlusMemberNew", weekStartDate, endDate);
            tasks.Add(biPlusMemberNewWeek);
            //var biPlusMemberNewMonth = BIBusiness.BIAPI_New<YTPlusMemberNewItemModel, YTPlusMemberNewRequest>(new YTPlusMemberNewRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = monthStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberNewMonth = BIBusiness.BIAPI_New<YTPlusMemberNewItemModel>(configMallID, "PlusMemberNew", monthStartDate, endDate);
            tasks.Add(biPlusMemberNewMonth);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ActivePlusMember");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【ActivePlusMember】");
            //}
            //var biActivePlusMember = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel, YTActivePlusMemberRequest>(new YTActivePlusMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = startDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActivePlusMember = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel>(configMallID, "ActivePlusMember", startDate, endDate);
            tasks.Add(biActivePlusMember);
            //var biActivePlusMemberWeek = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel, YTActivePlusMemberRequest>(new YTActivePlusMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = weekStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActivePlusMemberWeek = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel>(configMallID, "ActivePlusMember", weekStartDate, endDate);
            tasks.Add(biActivePlusMemberWeek);
            //var biActivePlusMemberMonth = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel, YTActivePlusMemberRequest>(new YTActivePlusMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = monthStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActivePlusMemberMonth = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel>(configMallID, "ActivePlusMember", monthStartDate, endDate);
            tasks.Add(biActivePlusMemberMonth);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "ActivePlusMemberTotal");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【ActivePlusMemberTotal】");
            //}
            //var biActivePlusMemberTotal = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel, YTActivePlusMemberRequest>(new YTActivePlusMemberRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = "2010-01-01",
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biActivePlusMemberTotal = BIBusiness.BIAPI_New<YTActivePlusMemberItemModel>(configMallID, "ActivePlusMemberTotal", "2010-01-01", endDate);
            tasks.Add(biActivePlusMemberTotal);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "PlusMemberConsume");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【PlusMemberConsume】");
            //}
            //var biPlusMemberConsume = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel, YTPlusMemberConsumeRequest>(new YTPlusMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = startDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberConsume = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel>(configMallID, "PlusMemberConsume", startDate, endDate);
            tasks.Add(biPlusMemberConsume);
            //var biPlusMemberConsumeWeek = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel, YTPlusMemberConsumeRequest>(new YTPlusMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = weekStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberConsumeWeek = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel>(configMallID, "PlusMemberConsume", weekStartDate, endDate);
            tasks.Add(biPlusMemberConsumeWeek);
            //var biPlusMemberConsumeMonth = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel, YTPlusMemberConsumeRequest>(new YTPlusMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = monthStartDate,
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberConsumeMonth = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel>(configMallID, "PlusMemberConsume", monthStartDate, endDate);
            tasks.Add(biPlusMemberConsumeMonth);

            //biRequestConfig = await BIBusiness.GetBIRequestConfig(configMallID, "PlusMemberConsumeTotal");
            //if (biRequestConfig == null)
            //{
            //    throw new NotSupportedException("未配置当前请求【PlusMemberConsumeTotal】");
            //}
            //var biPlusMemberConsumeTotal = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel, YTPlusMemberConsumeRequest>(new YTPlusMemberConsumeRequest()
            //{
            //    ProjectId = biRequestConfig.ProjectId,
            //    APIId = biRequestConfig.APIID,
            //    Action = biRequestConfig.Action,
            //    StartDate = "2010-01-01",
            //    EndDate = endDate,
            //    APIType = biRequestConfig.APIType,
            //});
            var biPlusMemberConsumeTotal = BIBusiness.BIAPI_New<YTPlusMemberConsumeItemModel>(configMallID, "PlusMemberConsumeTotal", "2010-01-01", endDate);
            tasks.Add(biPlusMemberConsumeTotal);

            await Task.WhenAll(tasks.ToArray());

            #endregion

            #region 处理BI数据
            //会员总数
            if (biPlusMemberTotal.Result.Count > 0)
            {
                foreach (var item in biPlusMemberTotal.Result)
                {

                    if (!dayDatas.ContainsKey(item._member_plus_extend_mall_name_dim))
                    {
                        dayDatas.Add(item._member_plus_extend_mall_name_dim, new YTOperationReportModel() { VIPType = 2, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._member_plus_extend_mall_name_dim) ? storeMallDic[item._member_plus_extend_mall_name_dim] : "", MallName = item._member_plus_extend_mall_name_dim });
                    }
                    dayDatas[item._member_plus_extend_mall_name_dim].VIP_TOTAL = item.distinct_totalcount_25008;

                    if (!weekDatas.ContainsKey(item._member_plus_extend_mall_name_dim))
                    {
                        weekDatas.Add(item._member_plus_extend_mall_name_dim, new YTOperationReportModel() { VIPType = 2, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._member_plus_extend_mall_name_dim) ? storeMallDic[item._member_plus_extend_mall_name_dim] : "", MallName = item._member_plus_extend_mall_name_dim });
                    }
                    weekDatas[item._member_plus_extend_mall_name_dim].VIP_TOTAL = item.distinct_totalcount_25008;

                    if (!monthDatas.ContainsKey(item._member_plus_extend_mall_name_dim))
                    {
                        monthDatas.Add(item._member_plus_extend_mall_name_dim, new YTOperationReportModel() { VIPType = 2, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._member_plus_extend_mall_name_dim) ? storeMallDic[item._member_plus_extend_mall_name_dim] : "", MallName = item._member_plus_extend_mall_name_dim });
                    }
                    monthDatas[item._member_plus_extend_mall_name_dim].VIP_TOTAL = item.distinct_totalcount_25008;

                    if (!TotalDatas.ContainsKey(item._member_plus_extend_mall_name_dim))
                    {
                        TotalDatas.Add(item._member_plus_extend_mall_name_dim, new YTOperationReportModel() { VIPType = 2, Type = 4, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._member_plus_extend_mall_name_dim) ? storeMallDic[item._member_plus_extend_mall_name_dim] : "", MallName = item._member_plus_extend_mall_name_dim });
                    }
                    TotalDatas[item._member_plus_extend_mall_name_dim].VIP_TOTAL = item.distinct_totalcount_25008;
                    TotalDatas[item._member_plus_extend_mall_name_dim].VIP_ADD = item.distinct_totalcount_25008;
                }
            }

            //新增会员数
            if (biPlusMemberNew.Result.Count > 0)
            {
                foreach (var item in biPlusMemberNew.Result)
                {
                    if (!dayDatas.ContainsKey(item._member_plus_extend_mall_name_dim))
                    {
                        dayDatas.Add(item._member_plus_extend_mall_name_dim, new YTOperationReportModel() { VIPType = 2, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._member_plus_extend_mall_name_dim) ? storeMallDic[item._member_plus_extend_mall_name_dim] : "", MallName = item._member_plus_extend_mall_name_dim });
                    }
                    dayDatas[item._member_plus_extend_mall_name_dim].VIP_ADD = item.distinct_totalcount_25008;
                }
            }
            if (biPlusMemberNewWeek.Result.Count > 0)
            {
                foreach (var item in biPlusMemberNewWeek.Result)
                {
                    if (!weekDatas.ContainsKey(item._member_plus_extend_mall_name_dim))
                    {
                        weekDatas.Add(item._member_plus_extend_mall_name_dim, new YTOperationReportModel() { VIPType = 2, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._member_plus_extend_mall_name_dim) ? storeMallDic[item._member_plus_extend_mall_name_dim] : "", MallName = item._member_plus_extend_mall_name_dim });
                    }
                    weekDatas[item._member_plus_extend_mall_name_dim].VIP_ADD += item.distinct_totalcount_25008;
                }
            }
            if (biPlusMemberNewMonth.Result.Count > 0)
            {
                foreach (var item in biPlusMemberNewMonth.Result)
                {
                    if (!monthDatas.ContainsKey(item._member_plus_extend_mall_name_dim))
                    {
                        monthDatas.Add(item._member_plus_extend_mall_name_dim, new YTOperationReportModel() { VIPType = 2, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item._member_plus_extend_mall_name_dim) ? storeMallDic[item._member_plus_extend_mall_name_dim] : "", MallName = item._member_plus_extend_mall_name_dim });
                    }
                    monthDatas[item._member_plus_extend_mall_name_dim].VIP_ADD += item.distinct_totalcount_25008;
                }
            }

            //活跃会员数
            if (biActivePlusMember.Result.Count > 0)
            {
                foreach (var item in biActivePlusMember.Result)
                {
                    if (!dayDatas.ContainsKey(item.mallname_dim))
                    {
                        dayDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    dayDatas[item.mallname_dim].VIP_ACTIVE = item.distinct_totalcount_13001;
                }
            }
            if (biActivePlusMemberWeek.Result.Count > 0)
            {
                foreach (var item in biActivePlusMemberWeek.Result)
                {
                    if (!weekDatas.ContainsKey(item.mallname_dim))
                    {
                        weekDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    weekDatas[item.mallname_dim].VIP_ACTIVE += item.distinct_totalcount_13001;
                }
            }
            if (biActivePlusMemberMonth.Result.Count > 0)
            {
                foreach (var item in biActivePlusMemberMonth.Result)
                {
                    if (!monthDatas.ContainsKey(item.mallname_dim))
                    {
                        monthDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    monthDatas[item.mallname_dim].VIP_ACTIVE += item.distinct_totalcount_13001;
                }
            }
            if (biActivePlusMemberTotal.Result.Count > 0)
            {
                foreach (var item in biActivePlusMemberTotal.Result)
                {
                    if (!TotalDatas.ContainsKey(item.mallname_dim))
                    {
                        TotalDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 4, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    TotalDatas[item.mallname_dim].VIP_ACTIVE = item.distinct_totalcount_13001;
                }
            }

            //会员消费信息
            if (biPlusMemberConsume.Result.Count > 0)
            {
                foreach (var item in biPlusMemberConsume.Result)
                {
                    if (!dayDatas.ContainsKey(item.mallname_dim))
                    {
                        dayDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 1, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    dayDatas[item.mallname_dim].COUNT_VIP = item.totalcount_25001;
                    dayDatas[item.mallname_dim].COUNT_TOTAL = item.totalcount_25001;
                    dayDatas[item.mallname_dim].AMOUNT_VIP = item.payment_amount_sum_25001;
                    dayDatas[item.mallname_dim].AMOUNT_TOTAL = item.payment_amount_sum_25001;
                    dayDatas[item.mallname_dim].AMOUNT_VIP_COUNT = item.distinct_totalcount_25001;
                    dayDatas[item.mallname_dim].MemberPrice = item.custommeasure51_25001;
                }
            }
            if (biPlusMemberConsumeWeek.Result.Count > 0)
            {
                foreach (var item in biPlusMemberConsumeWeek.Result)
                {
                    if (!weekDatas.ContainsKey(item.mallname_dim))
                    {
                        weekDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 2, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    weekDatas[item.mallname_dim].COUNT_VIP += item.totalcount_25001;
                    weekDatas[item.mallname_dim].COUNT_TOTAL += item.totalcount_25001;
                    weekDatas[item.mallname_dim].AMOUNT_VIP += item.payment_amount_sum_25001;
                    weekDatas[item.mallname_dim].AMOUNT_TOTAL += item.payment_amount_sum_25001;
                    weekDatas[item.mallname_dim].AMOUNT_VIP_COUNT += item.distinct_totalcount_25001;
                    weekDatas[item.mallname_dim].MemberPrice += item.custommeasure51_25001;
                }
            }
            if (biPlusMemberConsumeMonth.Result.Count > 0)
            {
                foreach (var item in biPlusMemberConsumeMonth.Result)
                {
                    if (!monthDatas.ContainsKey(item.mallname_dim))
                    {
                        monthDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 3, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    monthDatas[item.mallname_dim].COUNT_VIP += item.totalcount_25001;
                    monthDatas[item.mallname_dim].COUNT_TOTAL += item.totalcount_25001;
                    monthDatas[item.mallname_dim].AMOUNT_VIP += item.payment_amount_sum_25001;
                    monthDatas[item.mallname_dim].AMOUNT_TOTAL += item.payment_amount_sum_25001;
                    monthDatas[item.mallname_dim].AMOUNT_VIP_COUNT += item.distinct_totalcount_25001;
                    monthDatas[item.mallname_dim].MemberPrice += item.custommeasure51_25001;
                }
            }

            if (biPlusMemberConsumeTotal.Result.Count > 0)
            {
                foreach (var item in biPlusMemberConsumeTotal.Result)
                {
                    if (!TotalDatas.ContainsKey(item.mallname_dim))
                    {
                        TotalDatas.Add(item.mallname_dim, new YTOperationReportModel() { VIPType = 2, Type = 4, Date = reportDate, Store_No = storeMallDic.ContainsKey(item.mallname_dim) ? storeMallDic[item.mallname_dim] : "", MallName = item.mallname_dim });
                    }
                    TotalDatas[item.mallname_dim].COUNT_VIP = item.totalcount_25001;
                    TotalDatas[item.mallname_dim].COUNT_TOTAL = item.totalcount_25001;
                    TotalDatas[item.mallname_dim].AMOUNT_VIP = item.payment_amount_sum_25001;
                    TotalDatas[item.mallname_dim].AMOUNT_TOTAL = item.payment_amount_sum_25001;
                    TotalDatas[item.mallname_dim].AMOUNT_VIP_COUNT = item.distinct_totalcount_25001;
                    TotalDatas[item.mallname_dim].MemberPrice = item.custommeasure51_25001;
                }
            }

            #region 处理无数据商场
            foreach (var item in storeMallDic)
            {
                if (!dayDatas.ContainsKey(item.Key))
                {
                    dayDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 2,
                        Type = 1,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
                if (!weekDatas.ContainsKey(item.Key))
                {
                    weekDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 2,
                        Type = 2,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
                if (!monthDatas.ContainsKey(item.Key))
                {
                    monthDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 2,
                        Type = 3,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
                if (!TotalDatas.ContainsKey(item.Key))
                {
                    TotalDatas.Add(item.Key, new YTOperationReportModel()
                    {
                        VIPType = 2,
                        Type = 4,
                        Date = reportDate,
                        Store_No = item.Value,
                        MallName = item.Key
                    });
                }
            }
            #endregion

            var _result = dayDatas.Values.OrderBy(o => o.MallID).ToList();
            _result = _result.Concat(weekDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            _result = _result.Concat(monthDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            _result = _result.Concat(TotalDatas.Values.OrderBy(o => o.MallID).ToList()).ToList();
            result = result.Concat(_result.ToList()).ToList();

            #endregion

            #endregion


            return result;
        }
        #endregion

        #endregion

        #region 运达汇
        //迁移到Report/YunDaModeRepoer.cs中
        #endregion

        private async static Task<TResponse> MallcooAPI<TResponse>(string url, object request, TResponse response = null)
            where TResponse : class
        {
            var res = await PostAsync(url, JsonConvert.SerializeObject(request));
            if (response == null)
            {
                return JsonConvert.DeserializeObject<TResponse>(res);
            }
            else
            {
                return JsonConvert.DeserializeAnonymousType(res, response);
            }
        }
        private async static Task<TResponse> MallcooAPI<TResponse>(string url, string request, TResponse response = null)
    where TResponse : class
        {
            var res = await PostAsync(url, request);
            if (response == null)
            {
                return JsonConvert.DeserializeObject<TResponse>(res);
            }
            else
            {
                return JsonConvert.DeserializeAnonymousType(res, response);
            }
        }

        private async static Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }


    }
}