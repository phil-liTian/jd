using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.Entity.MallStatistics;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Report;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    // 吾悦会员报表
    public partial class ReportController : BaseController
    {
        #region 会员封存表
        /// <summary>
        /// 会员封存表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueMonthMemberReport)]
        public async Task<ActionResult> WuYueMonthReport()
        {
            ViewBag.LastMonth = DateTime.Now.AddMonths(-1).ToString("yyyy-MM");
            return View();
        }
        /// <summary>
        /// 会员封存表
        /// </summary>
        /// <param name="dayMonth"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueMonthMemberReport)]
        public async Task<ActionResult> MonthSealUpReport(DateTime dayMonth)
        {
            WuYueReport wuYueDailyReport = new WuYueReport();
            var list = await MallcooStatisticsBusiness.GetWuYueReportList(dayMonth, 0, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("mallName", typeof(string));
            dataTable.Columns.Add("member", typeof(int));
            dataTable.Columns.Add("memberAcc", typeof(int));
            dataTable.Columns.Add("activeMember", typeof(int));
            //dataTable.Columns.Add("consumeAmount(no supermarket)", typeof(decimal));
            //dataTable.Columns.Add("consumeAmount", typeof(decimal));
            dataTable.Columns.Add("returnAmount", typeof(decimal));
            dataTable.Columns.Add("checkAmountAll", typeof(decimal));
            dataTable.Columns.Add("checkAmount", typeof(decimal));
            try
            {
                list.ForEach(r =>
                {
                    var dr = dataTable.NewRow();
                    dr["mallName"] = r.MallName;
                    dr["member"] = r.Member;
                    dr["memberAcc"] = r.MemberAcc;
                    if (r.ActiveMember == null)
                    {
                        dr["activeMember"] = 0;
                    }
                    else
                    {
                        dr["activeMember"] = r.ActiveMember;
                    }
                    //if (r.ConsumeAmount == null)
                    //{
                    //    dr["consumeAmount"] = 0;
                    //}
                    //else
                    //{
                    //    dr["consumeAmount"] = r.ConsumeAmount;
                    //}
                    //dr["consumeAmount(no supermarket)"] = r.ConsumeAmount ?? 0;
                    //dr["consumeAmount"] = r.ConsumeAmountAll ?? 0;

                    dr["returnAmount"] = r.ReturnAmount;
                    dr["checkAmountAll"] = r.CheckAmountAll;
                    dr["checkAmount"] = r.CheckAmount;

                    dataTable.Rows.Add(dr);
                });
            }
            catch (Exception ex)
            {

                throw;
            }




            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet("月度会员统计表");
                //添加标题头
                //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 10));
                NPOI.SS.UserModel.IRow rowTitle = sheet.CreateRow(0);
                rowTitle.Height = 25 * 20;//设置行高
                var cellTitel = rowTitle.CreateCell(0);

                //给标题头添加格式
                NPOI.SS.UserModel.ICellStyle styleTitle = workbook.CreateCellStyle();
                styleTitle.Alignment = HorizontalAlignment.Center;//单元格水平居中
                IFont fontTitle = workbook.CreateFont();//新建一个字体样式对象
                fontTitle.Boldweight = short.MaxValue;//设置字体加粗样式
                fontTitle.FontHeightInPoints = 16;//设置字体大小
                styleTitle.SetFont(fontTitle);//使用SetFont方法将字体样式添加到单元格样式中
                cellTitel.CellStyle = styleTitle;
                cellTitel.SetCellValue("月度会员统计表");
                var headerRow = sheet.CreateRow(1);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(0, 25 * 256);
                sheet.SetColumnWidth(1, 20 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 20 * 256);
                sheet.SetColumnWidth(4, 20 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                sheet.SetColumnWidth(6, 35 * 256);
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
                    if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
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
                headerRow.Cells[0].SetCellValue("项目名称");
                headerRow.Cells[1].SetCellValue("本月新增会员");
                headerRow.Cells[2].SetCellValue("会员总数");
                headerRow.Cells[3].SetCellValue("本月活跃会员");
                //headerRow.Cells[4].SetCellValue("本月会员消费金额(不含超市)");
                //headerRow.Cells[5].SetCellValue("本月会员消费金额");

                headerRow.Cells[4].SetCellValue("非当月销售退货金额");
                headerRow.Cells[5].SetCellValue("本月会员消费金额");
                headerRow.Cells[6].SetCellValue("本月考核消费金额(不含超市)");

                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 2);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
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

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("月度会员报表{0}.xlsx", dayMonth.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        /// <summary>
        /// 会员封存表
        /// </summary>
        /// <param name="day"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueMonthMemberReport)]
        public async Task<ActionResult> MonthSealUpView(DateTime day, string jsFunc, int pageIndex = 0, int pageSize = 10)
        {
            var listRet = await MallcooStatisticsBusiness.GetWuYueReportList(day, 0, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Count, jsFunc + "({0})");
            ViewBag.pager1 = pager;
            return View(listRet.Skip((pageIndex - 1) * pageSize).Take(pageSize));
        }

        #endregion

        #region 南区会员统计表
        /// <summary>
        /// 南区会员统计表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueSouthMemberReport)]
        public async Task<ActionResult> WuYueSouthDailyReport()
        {
            return View();
        }
        /// <summary>
        /// 南区会员统计表(企划)
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueSouthMemberReport)]
        public async Task<ActionResult> SouthWuYuePlanningReport(DateTime day)
        {
            var list = await MallcooStatisticsBusiness.GetWuYueReportList(day, 2, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("mallName", typeof(string));
            dataTable.Columns.Add("member", typeof(int));
            dataTable.Columns.Add("memberAcc", typeof(int));
            dataTable.Columns.Add("activeMember", typeof(int));
            //dataTable.Columns.Add("consumeAmount(no supermarket)", typeof(decimal));
            //dataTable.Columns.Add("consumeAmount", typeof(decimal));
            dataTable.Columns.Add("consumeCount", typeof(int));
            dataTable.Columns.Add("consumeNum", typeof(int));
            dataTable.Columns.Add("consPrice", typeof(decimal));
            dataTable.Columns.Add("avgPrice", typeof(decimal));

            dataTable.Columns.Add("returnAmount", typeof(decimal));
            dataTable.Columns.Add("checkAmountAll", typeof(decimal));
            dataTable.Columns.Add("checkAmount", typeof(decimal));

            try
            {
                list.ForEach(r =>
                {
                    var dr = dataTable.NewRow();
                    dr["mallName"] = r.MallName;
                    if (r.Member == null)
                    {
                        dr["member"] = 0;
                    }
                    else
                    {
                        dr["member"] = r.Member;

                    }
                    if (r.MemberAcc == null)
                    {
                        dr["memberAcc"] = 0;
                    }
                    else
                    {
                        dr["memberAcc"] = r.MemberAcc;

                    }
                    if (r.ActiveMember == null)
                    {
                        dr["ActiveMember"] = 0;
                    }
                    else
                    {
                        dr["ActiveMember"] = r.ActiveMember;

                    }
                    //if (r.ConsumeAmount == null)
                    //{
                    //    dr["consumeAmount"] = 0;
                    //}
                    //else
                    //{
                    //    dr["consumeAmount"] = r.ConsumeAmount;

                    //}
                    //dr["consumeAmount(no supermarket)"] = r.ConsumeAmount ?? 0;
                    //dr["consumeAmount"] = r.ConsumeAmountAll ?? 0;
                    dr["returnAmount"] = r.ReturnAmount;
                    dr["checkAmountAll"] = r.CheckAmountAll;
                    dr["checkAmount"] = r.CheckAmount;

                    if (r.ConsumeCount == null)
                    {
                        dr["consumeCount"] = 0;
                    }
                    else
                    {
                        dr["consumeCount"] = r.ConsumeCount;

                    }
                    if (r.ConsumeNum == null)
                    {
                        dr["consumeNum"] = 0;
                    }
                    else
                    {
                        dr["consumeNum"] = r.ConsumeNum;
                    }
                    if (r.ConsPrice == null)
                    {
                        dr["consPrice"] = 0;
                    }
                    else
                    {
                        dr["consPrice"] = r.ConsPrice;

                    }
                    if (r.AvgPrice == null)
                    {
                        dr["avgPrice"] = 0;
                    }
                    else
                    {
                        dr["avgPrice"] = r.AvgPrice;

                    }
                    dataTable.Rows.Add(dr);
                });
            }
            catch (Exception ex)
            {

                throw;
            }




            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet("南区会员统计表(企划)");

                //添加标题头
                //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 10));
                NPOI.SS.UserModel.IRow rowTitle = sheet.CreateRow(0);
                rowTitle.Height = 25 * 20;//设置行高
                var cellTitel = rowTitle.CreateCell(0);

                //给标题头添加格式
                NPOI.SS.UserModel.ICellStyle styleTitle = workbook.CreateCellStyle();
                styleTitle.Alignment = HorizontalAlignment.Center;//单元格水平居中
                IFont fontTitle = workbook.CreateFont();//新建一个字体样式对象
                fontTitle.Boldweight = short.MaxValue;//设置字体加粗样式
                fontTitle.FontHeightInPoints = 16;//设置字体大小
                styleTitle.SetFont(fontTitle);//使用SetFont方法将字体样式添加到单元格样式中
                cellTitel.CellStyle = styleTitle;
                cellTitel.SetCellValue("南区会员统计表(企划)");

                var headerRow = sheet.CreateRow(1);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(0, 35 * 256);
                sheet.SetColumnWidth(1, 20 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 20 * 256);
                sheet.SetColumnWidth(4, 20 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                sheet.SetColumnWidth(6, 20 * 256);
                sheet.SetColumnWidth(7, 20 * 256);
                sheet.SetColumnWidth(8, 20 * 256);
                sheet.SetColumnWidth(9, 35 * 256);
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

                    if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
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


                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 8));
                headerRow.Cells[0].SetCellValue("项目名称");
                headerRow.Cells[1].SetCellValue("本月新增会员");
                headerRow.Cells[2].SetCellValue("会员总数");
                headerRow.Cells[3].SetCellValue("本月活跃会员");
                //headerRow.Cells[4].SetCellValue("本月会员消费金额(不含超市)");
                //headerRow.Cells[5].SetCellValue("本月会员消费金额");
                headerRow.Cells[4].SetCellValue("本月会员消费人数");
                headerRow.Cells[5].SetCellValue("本月会员消费次数");
                headerRow.Cells[6].SetCellValue("客单价");
                headerRow.Cells[7].SetCellValue("笔单价");

                headerRow.Cells[8].SetCellValue("非当月销售退货金额");
                headerRow.Cells[9].SetCellValue("本月考核消费金额");
                headerRow.Cells[10].SetCellValue("本月考核消费金额(不含超市)");


                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 2);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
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

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("南区会员统计表(企划){0}.xlsx", day.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        /// <summary>
        /// 南区会员统计表(企划)
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueSouthMemberReport)]
        public async Task<ActionResult> SouthWuYuePlanningView(DateTime day, string jsFunc, int pageIndex = 0, int pageSize = 10)
        {

            var listRet = await MallcooStatisticsBusiness.GetWuYueReportList(day, 2, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Count, jsFunc + "({0})");
            ViewBag.pager = pager;

            return View(listRet.Skip((pageIndex - 1) * pageSize).Take(pageSize));
        }
        /// <summary>
        /// 南区会员统计表(综管)
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueSouthMemberReport)]
        public async Task<ActionResult> SouthWuYueMultipleReport(DateTime day)
        {
            var list = await MallcooStatisticsBusiness.GetWuYueReportList(day, 2, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("areaName", typeof(string));
            dataTable.Columns.Add("mallName", typeof(string));
            dataTable.Columns.Add("memberAcc", typeof(int));
            dataTable.Columns.Add("member", typeof(int));
            dataTable.Columns.Add("weekMember", typeof(int));
            dataTable.Columns.Add("activeMember", typeof(int));
            dataTable.Columns.Add("consumeCount", typeof(int));
            dataTable.Columns.Add("lastYearActiveMember", typeof(int));
            dataTable.Columns.Add("phurchaseRate", typeof(decimal));
            //dataTable.Columns.Add("consumeAmount(no supermarket)", typeof(decimal));
            //dataTable.Columns.Add("consumeAmount", typeof(decimal));
            dataTable.Columns.Add("returnAmount", typeof(decimal));
            dataTable.Columns.Add("checkAmountAll", typeof(decimal));
            dataTable.Columns.Add("checkAmount", typeof(decimal));
            try
            {
                list.ForEach(r =>
                {
                    var dr = dataTable.NewRow();
                    dr["areaName"] = r.AreaName;
                    dr["mallName"] = r.MallName;
                    dr["memberAcc"] = r.MemberAcc;
                    dr["member"] = r.Member;
                    dr["weekMember"] = r.WeekMember;
                    dr["activeMember"] = r.ActiveMember;
                    if (r.ConsumeCount == null)
                    {
                        dr["consumeCount"] = 0;
                    }
                    else
                    {
                        dr["consumeCount"] = r.ConsumeCount;

                    }
                    dr["lastYearActiveMember"] = r.LastYearActiveMember;
                    if (r.PhurchaseRate == null)
                    {
                        dr["phurchaseRate"] = 0;
                    }
                    else
                    {
                        dr["phurchaseRate"] = r.PhurchaseRate;

                    }
                    //dr["consumeAmount(no supermarket)"] = r.ConsumeAmount ?? 0;
                    //dr["consumeAmount"] = r.ConsumeAmountAll ?? 0;
                    dr["returnAmount"] = r.ReturnAmount;
                    dr["checkAmountAll"] = r.CheckAmountAll;
                    dr["checkAmount"] = r.CheckAmount;

                    dataTable.Rows.Add(dr);
                });

            }
            catch (Exception ex)
            {

                throw;
            }



            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet("南区会员统计表(综管)");
                //添加标题头
                //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 10));
                NPOI.SS.UserModel.IRow rowTitle = sheet.CreateRow(0);
                rowTitle.Height = 25 * 20;//设置行高
                var cellTitel = rowTitle.CreateCell(0);

                //给标题头添加格式
                NPOI.SS.UserModel.ICellStyle styleTitle = workbook.CreateCellStyle();
                styleTitle.Alignment = HorizontalAlignment.Center;//单元格水平居中
                IFont fontTitle = workbook.CreateFont();//新建一个字体样式对象
                fontTitle.Boldweight = short.MaxValue;//设置字体加粗样式
                fontTitle.FontHeightInPoints = 16;//设置字体大小
                styleTitle.SetFont(fontTitle);//使用SetFont方法将字体样式添加到单元格样式中
                cellTitel.CellStyle = styleTitle;
                cellTitel.SetCellValue("南区会员统计表(综管)");

                var headerRow = sheet.CreateRow(1);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(0, 20 * 256);
                sheet.SetColumnWidth(1, 35 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 20 * 256);
                sheet.SetColumnWidth(4, 20 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                sheet.SetColumnWidth(6, 20 * 256);
                sheet.SetColumnWidth(7, 20 * 256);
                sheet.SetColumnWidth(8, 20 * 256);
                sheet.SetColumnWidth(9, 20 * 256);
                sheet.SetColumnWidth(10, 20 * 256);
                sheet.SetColumnWidth(11, 35 * 256);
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
                    if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
                    {
                        _cell.CellStyle = moneyStyle;

                    }
                    else
                    {
                        _cell.CellStyle = cellStyleAllCenter;
                    }
                    if (column.Caption == "phurchaseRate")
                    {
                        _cell.CellStyle = pecentStyle;
                    }

                    _cell.SetCellValue(column.ColumnName);
                }


                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 10));
                headerRow.Cells[0].SetCellValue("区域名称");
                headerRow.Cells[1].SetCellValue("项目名称");
                headerRow.Cells[2].SetCellValue("会员总数");
                headerRow.Cells[3].SetCellValue("本月新增会员数");
                headerRow.Cells[4].SetCellValue("上周新增会员数");
                headerRow.Cells[5].SetCellValue("本月活跃会员数");
                headerRow.Cells[6].SetCellValue("本月会员消费人数");
                headerRow.Cells[7].SetCellValue("过去一年有效会员数");
                headerRow.Cells[8].SetCellValue("购买率");
                //headerRow.Cells[9].SetCellValue("本月会员消费金额(不含超市)");
                //headerRow.Cells[10].SetCellValue("本月会员消费金额");
                headerRow.Cells[9].SetCellValue("非当月销售退货金额");
                headerRow.Cells[10].SetCellValue("本月考核消费金额");
                headerRow.Cells[11].SetCellValue("本月考核消费金额(不含超市)");
                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 2);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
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

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("南区会员统计表(企划){0}.xlsx", day.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        /// <summary>
        /// 南区会员统计表(综管)
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueSouthMemberReport)]
        public async Task<ActionResult> SouthWuYueMultipleView(DateTime day, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var listRet = await MallcooStatisticsBusiness.GetWuYueReportList(day, 2, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Skip((pageIndex - 1) * pageSize).Take(pageSize));
        }

        #endregion

        #region 北区会员统计表

        /// <summary>
        /// 北区会员统计表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueNorthMemberReport)]
        public async Task<ActionResult> WuYueNorthDailyReport()
        {
            return View();
        }
        /// <summary>
        /// 北区会员统计表
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueNorthMemberReport)]
        public async Task<ActionResult> NorthWuYueReport(DateTime day)
        {

            var list = await MallcooStatisticsBusiness.GetWuYueReportList(day, 1, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("mallName", typeof(string));
            dataTable.Columns.Add("member", typeof(int));
            dataTable.Columns.Add("memberAcc", typeof(int));
            dataTable.Columns.Add("activeMember", typeof(int));
            //dataTable.Columns.Add("consumeAmount(no supermarket)", typeof(decimal));
            //dataTable.Columns.Add("consumeAmount", typeof(decimal));
            dataTable.Columns.Add("consumeCount", typeof(int));
            dataTable.Columns.Add("consumeNum", typeof(int));
            dataTable.Columns.Add("consPrice", typeof(decimal));
            dataTable.Columns.Add("avgPrice", typeof(decimal));

            dataTable.Columns.Add("returnAmount", typeof(decimal));
            dataTable.Columns.Add("checkAmountAll", typeof(decimal));
            dataTable.Columns.Add("checkAmount", typeof(decimal));
            try
            {
                list.ForEach(r =>
                {
                    var dr = dataTable.NewRow();
                    dr["mallName"] = r.MallName;
                    dr["member"] = r.Member;
                    dr["memberAcc"] = r.MemberAcc;
                    dr["activeMember"] = r.ActiveMember;
                    //dr["consumeAmount(no supermarket)"] = r.ConsumeAmount ?? 0;
                    //dr["consumeAmount"] = r.ConsumeAmountAll ?? 0;
                    dr["returnAmount"] = r.ReturnAmount;
                    dr["checkAmountAll"] = r.CheckAmountAll;
                    dr["checkAmount"] = r.CheckAmount;
                    if (r.ConsumeCount == null)
                    {
                        dr["consumeCount"] = 0;
                    }
                    else
                    {
                        dr["consumeCount"] = r.ConsumeCount;
                    }
                    if (r.ConsumeNum == null)
                    {
                        dr["consumeNum"] = 0;
                    }
                    else
                    {
                        dr["consumeNum"] = r.ConsumeNum;
                    }
                    if (r.ConsPrice == null)
                    {
                        dr["consPrice"] = 0;
                    }
                    else
                    {
                        dr["consPrice"] = r.ConsPrice;
                    }
                    if (r.AvgPrice == null)
                    {
                        dr["avgPrice"] = 0;
                    }
                    else
                    {
                        dr["avgPrice"] = r.AvgPrice;
                    }
                    dataTable.Rows.Add(dr);
                });
            }
            catch (Exception ex)
            {

                throw;
            }


            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet("北区会员统计表");
                //添加标题头
                //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 10));
                NPOI.SS.UserModel.IRow rowTitle = sheet.CreateRow(0);
                rowTitle.Height = 25 * 20;//设置行高
                var cellTitel = rowTitle.CreateCell(0);

                //给标题头添加格式
                NPOI.SS.UserModel.ICellStyle styleTitle = workbook.CreateCellStyle();
                styleTitle.Alignment = HorizontalAlignment.Center;//单元格水平居中
                IFont fontTitle = workbook.CreateFont();//新建一个字体样式对象
                fontTitle.Boldweight = short.MaxValue;//设置字体加粗样式
                fontTitle.FontHeightInPoints = 16;//设置字体大小
                styleTitle.SetFont(fontTitle);//使用SetFont方法将字体样式添加到单元格样式中
                cellTitel.CellStyle = styleTitle;
                cellTitel.SetCellValue("北区会员统计表");
                var headerRow = sheet.CreateRow(1);
                var cellStyleAllCenter = workbook.CreateCellStyle();
                cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                ICellStyle moneyStyle = workbook.CreateCellStyle();
                moneyStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                moneyStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                sheet.SetColumnWidth(0, 35 * 256);
                sheet.SetColumnWidth(1, 20 * 256);
                sheet.SetColumnWidth(2, 20 * 256);
                sheet.SetColumnWidth(3, 20 * 256);
                sheet.SetColumnWidth(4, 20 * 256);
                sheet.SetColumnWidth(5, 20 * 256);
                sheet.SetColumnWidth(6, 20 * 256);
                sheet.SetColumnWidth(7, 20 * 256);
                sheet.SetColumnWidth(8, 20 * 256);
                sheet.SetColumnWidth(9, 20 * 256);
                sheet.SetColumnWidth(10, 35 * 256);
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
                    if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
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


                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 9));
                headerRow.Cells[0].SetCellValue("项目名称");
                headerRow.Cells[1].SetCellValue("本月新增会员");
                headerRow.Cells[2].SetCellValue("会员总数");
                headerRow.Cells[3].SetCellValue("本月活跃会员");
                //headerRow.Cells[4].SetCellValue("本月会员消费金额(不含超市)");
                //headerRow.Cells[5].SetCellValue("本月会员消费金额");
                headerRow.Cells[4].SetCellValue("本月会员消费人数");
                headerRow.Cells[5].SetCellValue("本月会员消费次数");
                headerRow.Cells[6].SetCellValue("客单价");
                headerRow.Cells[7].SetCellValue("笔单价");
                headerRow.Cells[8].SetCellValue("非当月销售退货金额");
                headerRow.Cells[9].SetCellValue("本月考核消费金额");
                headerRow.Cells[10].SetCellValue("本月考核消费金额(不含超市)");
                var cellStyleRight = workbook.CreateCellStyle();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dataRow = sheet.CreateRow(dataTable.Rows.IndexOf(row) + 2);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        var _cell = dataRow.CreateCell(column.Ordinal);
                        if (column.Caption.Contains("consumeAmount") || column.Caption == "consPrice" || column.Caption == "avgPrice")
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

                }

                workbook.Write(memoryStream);
                var fileName = string.Format("北区会员统计表{0}.xlsx", day.ToString("yyyy_MM_dd"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

        }
        /// <summary>
        /// 北区会员统计表
        /// </summary>
        /// <param name="day"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueNorthMemberReport)]
        public async Task<ActionResult> NorthWuYueView(DateTime day, string jsFunc, int pageIndex = 0, int pageSize = 10)
        {

            var listRet = await MallcooStatisticsBusiness.GetWuYueReportList(day, 1, Identity.CMSUser.MallIDList, Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Skip((pageIndex - 1) * pageSize).Take(pageSize));
        }

        #endregion

        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYPromotionReport()
        {

            return View();
        }

        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYPromotionReportExport(long projectId, string day)
        {
            try
            {
                var mallList = await WYPromotionReportData(projectId, day);
                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    //表头格式
                    var _cell = headerRow.CreateCell(0);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("商场名称");
                    _cell = headerRow.CreateCell(1);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("促销类型");
                    _cell = headerRow.CreateCell(2);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("数量");
                    _cell = headerRow.CreateCell(3);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("新增数量");
                    _cell = headerRow.CreateCell(4);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("促销名称");
                    _cell = headerRow.CreateCell(5);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("参与人数");
                    _cell = headerRow.CreateCell(6);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("次数");
                    _cell = headerRow.CreateCell(7);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("剩余库存");
                    _cell = headerRow.CreateCell(8);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("促销时间");

                    int nowRowIndex = 1;
                    foreach (var mall in mallList)
                    {
                        int startRow = nowRowIndex;
                        int endRow = nowRowIndex;
                        //var tuans = mall.Value[0];
                        //var promotions = mall.Value[1];
                        //var activitys = mall.Value[2];

                        int cell0RowIndex = nowRowIndex;
                        WYPromotionReportItemModel lastItem = null;
                        NPOI.SS.UserModel.IRow lastRow = null;
                        string mallName = "";
                        foreach (var group in mall.Value)
                        {
                            mallName = group.MallName;
                            if (group.Items.Count > 0)
                            {
                                //促销类型
                                int cell1RowIndex = nowRowIndex;

                                //数量
                                int cell2RowIndex = nowRowIndex;

                                //新增数量
                                int cell3RowIndex = nowRowIndex;
                                //nowRowIndex++;
                                foreach (var item in group.Items)
                                {
                                    lastItem = item.Value;
                                    var row = sheet.CreateRow(nowRowIndex);
                                    //0，1，2，3都为合并行
                                    lastRow = row;
                                    //if (cell0RowIndex == nowRowIndex)
                                    //{
                                    row.CreateCell(0).SetCellValue(group.MallName);
                                    //}
                                    //if (cell1RowIndex == nowRowIndex)
                                    //{
                                    row.CreateCell(1).SetCellValue(group.Title);
                                    row.CreateCell(2).SetCellValue(group.Num);
                                    row.CreateCell(3).SetCellValue(group.NewNum);
                                    //}

                                    nowRowIndex++;

                                    row.CreateCell(4).SetCellValue(item.Value.ItemName);
                                    row.CreateCell(5).SetCellValue(item.Value.UserCount);
                                    row.CreateCell(6).SetCellValue(item.Value.UserJoinCount);
                                    row.CreateCell(7).SetCellValue(item.Value.Inventory);
                                    if (item.Value.BeginTime.HasValue && item.Value.EndTime.HasValue)
                                    {
                                        row.CreateCell(8).SetCellValue(item.Value.BeginTime.Value.ToString("yyyy-MM-dd hh:mm:ss") + " - " + item.Value.EndTime.Value.ToString("yyyy-MM-dd hh:mm:ss"));
                                    }
                                }
                                //合并单元格
                                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell1RowIndex, nowRowIndex - 1, 1, 1));
                                //合并单元格
                                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell2RowIndex, nowRowIndex - 1, 2, 2));
                                //合并单元格
                                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell3RowIndex, nowRowIndex - 1, 3, 3));
                                lastRow.CreateCell(1).SetCellValue(group.Title);
                                lastRow.CreateCell(2).SetCellValue(group.Num);
                                lastRow.CreateCell(3).SetCellValue(group.NewNum);
                            }
                        }
                        if (lastRow != null && lastItem != null)
                        {
                            //合并单元格
                            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell0RowIndex, nowRowIndex - 1, 0, 0));
                            lastRow.CreateCell(0).SetCellValue(mallName);
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("团购优惠 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYPromotionReportDetail(long projectId, string day)
        {
            return View(await WYPromotionReportData(projectId, day));
        }

        public async Task<Dictionary<long, WYPromotionReportModel[]>> WYPromotionReportData(long projectId, string day)
        {
            //获取配置
            long mallid = 10653L;
#if DEBUG
            mallid = 10008;
#endif
            var configRes = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallid, "XC_Report");
            var configAPIIDs = JsonConvert.DeserializeObject<Dictionary<long, List<string>>>(configRes.ConfigValue);
            var apiids = configAPIIDs[projectId];
            var mallList = new Dictionary<long, WYPromotionReportModel[]>();
            DateTime dayTime = DateTime.Parse(day);
#if DEBUG
            //debug
            mallList.Add(10008, new WYPromotionReportModel[] {
                new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "团购",
                            MallName = "商场10008",
                            MallID = 10008,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "优惠",
                            MallName = "商场10008",
                            MallID = 10008,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "报名活动",
                            MallName = "商场10008",
                            MallID = 10008,
                        }
            });
#endif

            //获取BI团购
            var biRequest1 = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[7],
                StartDate = day,
                EndDate = day,
                HasBIWebData = true,
            };

            var biResponse1 = await BIBusiness.BIAPI<XCBuyTuanCountBIResponse, BIEventRequest>(biRequest1);


            //获取BI优惠

            var biRequest2 = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[0],
                StartDate = day,
                EndDate = day,
                HasBIWebData = true,
            };
            var biResponse2 = await BIBusiness.BIAPI<XCPromotionCouponCountBIResponse, BIEventRequest>(biRequest2);


            //获取BI报名活动
            var biRequest3 = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[6],
                StartDate = day,
                EndDate = day,
                HasBIWebData = true,
            };
            var biResponse3 = await BIBusiness.BIAPI<XCActivityJoinCountBIResponse, BIEventRequest>(biRequest3);

            //Response.Write(JsonConvert.SerializeObject(biResponse1));
            //Response.Write("<br />");
            //Response.Write(JsonConvert.SerializeObject(biResponse2));
            //Response.Write("<br />");
            //Response.Write(JsonConvert.SerializeObject(biResponse3));
            //Response.Write("<br />");

            foreach (var item in biResponse1.biWebTable.current.result)
            {
                if (!mallList.ContainsKey(item.mallid_dim))
                {
                    mallList.Add(item.mallid_dim, new WYPromotionReportModel[3] {
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "团购",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "优惠",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "报名活动",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        }
                    });
                }
                mallList[item.mallid_dim][0].Num++;
                mallList[item.mallid_dim][0].Items.Add(item.groupon_id_dim, new WYPromotionReportItemModel()
                {
                    ItemID = item.groupon_id_dim,
                    ItemName = item.tuanname_dim,
                    UserCount = item.distinct_totalcount_20001.HasValue ? item.distinct_totalcount_20001.Value : 0,
                    UserJoinCount = item.order_product_amount_sum_20001.HasValue ? item.order_product_amount_sum_20001.Value : 0,
                });
                if (item.order_product_amount_sum_20001_value.HasValue && item.order_product_amount_sum_20001_value.Value == 0)
                {
                    mallList[item.mallid_dim][0].NewNum++;
                }

            }

            foreach (var item in biResponse2.biWebTable.current.result)
            {
                if (!mallList.ContainsKey(item.mallid_dim))
                {
                    mallList.Add(item.mallid_dim, new WYPromotionReportModel[3] {
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "团购",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "优惠",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "报名活动",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        }
                    });
                }
                mallList[item.mallid_dim][1].Num++;
                mallList[item.mallid_dim][1].Items.Add(item.coupon_id_dim, new WYPromotionReportItemModel()
                {
                    ItemID = item.coupon_id_dim,
                    ItemName = item.coupon_name_extend_dim,
                    UserCount = item.distinct_totalcount_21001.HasValue ? item.distinct_totalcount_21001.Value : 0,
                    UserJoinCount = item.totalcount_21001.HasValue ? item.totalcount_21001.Value : 0,
                });
                if (item.totalcount_21001_value.HasValue && item.totalcount_21001_value.Value == 0)
                {
                    mallList[item.mallid_dim][1].NewNum++;
                }
            }

            foreach (var item in biResponse3.biWebTable.current.result)
            {
                if (!mallList.ContainsKey(item.mallid_dim))
                {
                    mallList.Add(item.mallid_dim, new WYPromotionReportModel[3] {
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "团购",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "优惠",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        },
                    new WYPromotionReportModel()
                        {
                            Items = new Dictionary<long, WYPromotionReportItemModel>(),
                            Title = "报名活动",
                            MallName = item.mallname_dim,
                            MallID = item.mallid_dim,
                        }
                    });
                }
                mallList[item.mallid_dim][2].Num += 1;
                mallList[item.mallid_dim][2].Items.Add(item.activity_id_dim, new WYPromotionReportItemModel()
                {
                    ItemID = item.activity_id_dim,
                    ItemName = item.activity_name_dim,
                    UserCount = item.distinct_totalcount_15003.HasValue ? item.distinct_totalcount_15003.Value : 0,
                    UserJoinCount = item.totalcount_15003.HasValue ? item.totalcount_15003.Value : 0,
                });
                if (item.totalcount_15003_value.HasValue && item.totalcount_15003_value.Value == 0)
                {
                    mallList[item.mallid_dim][2].NewNum++;
                }
            }

            foreach (var mall in mallList)
            {
                var tuans = mall.Value[0];
                var promotions = mall.Value[1];
                var activitys = mall.Value[2];

                if (tuans.Items.Count != 0)
                {

                    //获取后台配置团购
                    var tuanConfigRes = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetTuanListByIdsAsync(new Tuan.API.ContractModel.TuanList.GetTuanListByIdsRequest()
                    {
                        TuanIDList = tuans.Items.Values.Select(o => o.ItemID).ToList()
                    });
                    if (tuanConfigRes.Code == 1 && tuanConfigRes.Data != null && tuanConfigRes.Data.Count > 0)
                    {
                        var tuanConfigs = tuanConfigRes.Data.Tuans.ToList();
                        foreach (var item in tuanConfigs)
                        {
                            ////团购时间判断
                            //if (item.BeginTime.Date > dayTime || item.EndTime.Date < dayTime)
                            //{
                            //    continue;
                            //}
                            ////tuans.Num++;
                            //////新增团购
                            ////if (item.BeginTime.Date == dayTime)
                            ////{
                            ////    tuans.NewNum++;
                            ////}

                            if (mall.Value[0].Items.ContainsKey(item.ID))
                            {
                                //mall.Value[0].Items.Add(item.ID, new WYPromotionReportItemModel()
                                //{
                                //    ItemID = item.ID,
                                //    ItemName = item.Name,
                                //});
                                mall.Value[0].Items[item.ID].Inventory = item.Stock;
                                mall.Value[0].Items[item.ID].BeginTime = item.BeginTime;
                                mall.Value[0].Items[item.ID].EndTime = item.EndTime;
                            }
                        }

                    }
                }

                if (promotions.Items.Count != 0)
                {
                    //var promotionRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetPromotionBatchByIDList(new Promotion.Service.ContractModel.Promotion.GetPromotionBatchByIDRequest()
                    //{
                    //    PromotionIDList = promotions.Items.Values.Select(o => o.ItemID).ToList()
                    //});
                    //if (promotionRes.Code == 1 && promotionRes.Data != null && promotionRes.Data.Count > 0)
                    //{
                    //    foreach (var item in promotionRes.Data)
                    //    {
                    //        if (promotions.Items.ContainsKey(item.ID))
                    //        {
                    //            promotions.Items[item.ID].BeginTime = item.StartTime;
                    //            promotions.Items[item.ID].EndTime = item.EndTime;
                    //        }
                    //    }
                    //}
                    //优惠只包含优惠券信息，所以只处理固定有效期的优惠券
                    var couponsRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDsParam()
                    {
                        CVRSearchList = promotions.Items.Keys.Select(o => new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRSearch()
                        {
                            MallID = mall.Key,
                            CVRID = o
                        }).ToList()
                    });
                    if (couponsRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponsRes.Data != null && couponsRes.Data.CVRModelList != null && couponsRes.Data.CVRModelList.Count > 0)
                    {
                        foreach (var item in couponsRes.Data.CVRModelList)
                        {
                            if (item.IndateType == CouponCenter.Enum.IndateType.Fixed)
                            {
                                promotions.Items[item.CVRID].BeginTime = item.FixedDateBegin;
                                promotions.Items[item.CVRID].EndTime = item.FixedDateEnd;
                            }
                        }
                    }
                }
                if (activitys.Items.Count != 0)
                {
                    var activityRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetActivityBatchByIDList(new Promotion.Service.ContractModel.Activity.GetActivityBatchByIDRequest()
                    {
                        ActivityIDList = activitys.Items.Keys.ToList()
                    });
                    if (activityRes.Code == 1 && activityRes.Data != null && activityRes.Data.Count > 0)
                    {
                        foreach (var item in activityRes.Data)
                        {
                            if (activitys.Items.ContainsKey(item.ID))
                            {
                                activitys.Items[item.ID].BeginTime = item.StartTime;
                                activitys.Items[item.ID].EndTime = item.EndTime;
                            }
                        }
                    }
                }
            }

            return mallList;
        }

        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYMemberMonthReport(long mallId = 0)
        {
            ViewBag.MallID = mallId;
            return View();
        }
        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYMemberMonthReportExport(long projectId, string startTime, string endTime, long mallId = 0)
        {
            try
            {
                var data = await WYMemberMonthReportData(projectId, startTime, endTime, mallId);
                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    //表头格式
                    var _cell = headerRow.CreateCell(0);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("广场名称");
                    _cell = headerRow.CreateCell(1);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("月份");
                    _cell = headerRow.CreateCell(2);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("新增会员数");
                    _cell = headerRow.CreateCell(3);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("活跃会员数");
                    _cell = headerRow.CreateCell(4);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("累计会员数");
                    _cell = headerRow.CreateCell(5);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员活跃度（单月）");
                    _cell = headerRow.CreateCell(6);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费金额");
                    _cell = headerRow.CreateCell(7);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员购买人数");
                    _cell = headerRow.CreateCell(8);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费笔数");
                    _cell = headerRow.CreateCell(9);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员客单价");
                    _cell = headerRow.CreateCell(10);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费笔单价");
                    int nowRowIndex = 1;
                    foreach (var mall in data)
                    {
                        if (mall.Months.Count > 0)
                        {
                            int cell0RowIndex = nowRowIndex;
                            //int cell1RowIndex = nowRowIndex;
                            NPOI.SS.UserModel.IRow lastRow = null;
                            foreach (var item in mall.Months)
                            {
                                //var row = sheet.CreateRow(nowRowIndex);
                                //0，1，2都为合并行
                                var row = sheet.CreateRow(nowRowIndex);
                                lastRow = row;
                                row.CreateCell(0).SetCellValue(mall.MallName);
                                row.CreateCell(1).SetCellValue(item.MonthCN);
                                row.CreateCell(2).SetCellValue(item.NewNum);
                                row.CreateCell(3).SetCellValue(item.ActiveNum);
                                row.CreateCell(4).SetCellValue(item.TotalNum);
                                row.CreateCell(5).SetCellValue(item.ActiveRait);
                                row.CreateCell(6).SetCellValue(item.ConsumeMoney);
                                row.CreateCell(7).SetCellValue(item.ConsumeUserNum);
                                row.CreateCell(8).SetCellValue(item.ConsumeNum);
                                row.CreateCell(9).SetCellValue(item.ConsumePrice);
                                row.CreateCell(10).SetCellValue(item.ConsumeUserPrice);
                                nowRowIndex++;
                            }
                            //合并单元格
                            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell0RowIndex, nowRowIndex - 1, 0, 0));
                            //合并单元格
                            //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell1RowIndex, nowRowIndex - 1, 1, 1));
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("会员月度 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYMemberMonthReportMergeExport(long projectId, string startTime, string endTime, long mallId = 0)
        {
            try
            {
                var data = await WYMemberMonthReportData(projectId, startTime, endTime, mallId);
                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    //表头格式
                    var _cell = headerRow.CreateCell(0);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("广场名称");
                    _cell = headerRow.CreateCell(1);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("月份");
                    _cell = headerRow.CreateCell(2);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("新增会员数");
                    _cell = headerRow.CreateCell(3);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("活跃会员数");
                    _cell = headerRow.CreateCell(4);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("累计会员数");
                    _cell = headerRow.CreateCell(5);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员活跃度（单月）");
                    _cell = headerRow.CreateCell(6);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费金额");
                    _cell = headerRow.CreateCell(7);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员购买人数");
                    _cell = headerRow.CreateCell(8);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费笔数");
                    _cell = headerRow.CreateCell(9);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员客单价");
                    _cell = headerRow.CreateCell(10);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费笔单价");
                    int nowRowIndex = 1;
                    foreach (var mall in data)
                    {
                        if (mall.Months.Count > 0)
                        {
                            int cell0RowIndex = nowRowIndex;
                            //int cell1RowIndex = nowRowIndex;
                            NPOI.SS.UserModel.IRow lastRow = null;


                            for (int i = 1; i < mall.Months.Count; i++)
                            {
                                mall.Months[0].NewNum += mall.Months[i].NewNum;
                                mall.Months[0].ActiveNum += mall.Months[i].ActiveNum;
                                mall.Months[0].ConsumeMoney += mall.Months[i].ConsumeMoney;
                                mall.Months[0].ConsumeUserNum += mall.Months[i].ConsumeUserNum;
                                mall.Months[0].ConsumeNum += mall.Months[i].ConsumeNum;
                                //mall.Months[0].ConsumePrice += mall.Months[i].ConsumePrice;
                                //mall.Months[0].ConsumeUserPrice += mall.Months[i].ConsumeUserPrice;
                            }
                            mall.Months[0].Month = $"{mall.Months[0].MonthCN}-{mall.Months[mall.Months.Count - 1].MonthCN}";
                            //累计会员数
                            mall.Months[0].TotalNum = mall.TotalNum;
                            //计算活跃度
                            if (mall.Months[0].TotalNum > 0)
                            {
                                mall.Months[0].ActiveRait = Math.Round((double)mall.Months[0].ActiveNum / mall.Months[0].TotalNum, 2);
                            }
                            //计算客单价
                            if (mall.Months[0].ConsumeNum > 0)
                            {
                                mall.Months[0].ConsumePrice = Math.Round((double)mall.Months[0].ConsumeMoney / mall.Months[0].ConsumeUserNum, 2);
                            }
                            //计算笔单价
                            if (mall.Months[0].ConsumeNum > 0)
                            {
                                mall.Months[0].ConsumeUserPrice = Math.Round((double)mall.Months[0].ConsumeMoney / mall.Months[0].ConsumeNum, 2);
                            }

                            var item = mall.Months[0];
                            //var row = sheet.CreateRow(nowRowIndex);
                            //0，1，2都为合并行
                            var row = sheet.CreateRow(nowRowIndex);
                            lastRow = row;
                            row.CreateCell(0).SetCellValue(mall.MallName);
                            row.CreateCell(1).SetCellValue(item.Month);
                            row.CreateCell(2).SetCellValue(item.NewNum);
                            row.CreateCell(3).SetCellValue(item.ActiveNum);
                            row.CreateCell(4).SetCellValue(item.TotalNum);
                            row.CreateCell(5).SetCellValue(item.ActiveRait);
                            row.CreateCell(6).SetCellValue(item.ConsumeMoney);
                            row.CreateCell(7).SetCellValue(item.ConsumeUserNum);
                            row.CreateCell(8).SetCellValue(item.ConsumeNum);
                            row.CreateCell(9).SetCellValue(item.ConsumePrice);
                            row.CreateCell(10).SetCellValue(item.ConsumeUserPrice);
                            nowRowIndex++;
                            //合并单元格
                            //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell0RowIndex, nowRowIndex - 1, 0, 0));
                            //合并单元格
                            //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell1RowIndex, nowRowIndex - 1, 1, 1));
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("会员月度汇总 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYMemberMonthReportNoMonthExport(long projectId, string startTime, string endTime, long mallId = 0)
        {
            try
            {
                var data = await WYMemberMonthReportNoMonthData(projectId, startTime, endTime, mallId);
                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    //表头格式
                    var _cell = headerRow.CreateCell(0);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("广场名称");
                    _cell = headerRow.CreateCell(1);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("新增会员数");
                    _cell = headerRow.CreateCell(2);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("活跃会员数");
                    _cell = headerRow.CreateCell(3);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("累计会员数");
                    _cell = headerRow.CreateCell(4);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员活跃度（单月）");
                    _cell = headerRow.CreateCell(5);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费金额");
                    _cell = headerRow.CreateCell(6);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员购买人数");
                    _cell = headerRow.CreateCell(7);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费笔数");
                    _cell = headerRow.CreateCell(8);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员客单价");
                    _cell = headerRow.CreateCell(9);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("会员消费笔单价");
                    int nowRowIndex = 1;
                    foreach (var mall in data)
                    {
                        if (mall.MergeMonthData != null)
                        {
                            int cell0RowIndex = nowRowIndex;
                            //int cell1RowIndex = nowRowIndex;
                            NPOI.SS.UserModel.IRow lastRow = null;
                            var row = sheet.CreateRow(nowRowIndex);
                            var item = mall.MergeMonthData;

                            lastRow = row;
                            row.CreateCell(0).SetCellValue(mall.MallName);
                            row.CreateCell(1).SetCellValue(item.NewNum);
                            row.CreateCell(2).SetCellValue(item.ActiveNum);
                            row.CreateCell(3).SetCellValue(mall.TotalNum);
                            row.CreateCell(4).SetCellValue(item.ActiveRait);
                            row.CreateCell(5).SetCellValue(item.ConsumeMoney);
                            row.CreateCell(6).SetCellValue(item.ConsumeUserNum);
                            row.CreateCell(7).SetCellValue(item.ConsumeNum);
                            row.CreateCell(8).SetCellValue(item.ConsumePrice);
                            row.CreateCell(9).SetCellValue(item.ConsumeUserPrice);
                            nowRowIndex++;

                            //合并单元格
                            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell0RowIndex, nowRowIndex - 1, 0, 0));
                            //合并单元格
                            //sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell1RowIndex, nowRowIndex - 1, 1, 1));
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("会员汇总统计 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }
        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYMemberMonthReportDetail(long projectId, string startTime, string endTime, long mallId = 0)
        {

            return View(await WYMemberMonthReportData(projectId, startTime, endTime, mallId));
        }
        public async Task<List<WYMemberMonthReportModel>> WYMemberMonthReportData(long projectId, string startTime, string endTime, long mallId = 0)
        {
            var mallList = new Dictionary<long, WYMemberMonthReportModel>();
            //获取配置
            long exMallId = 10653L;
#if DEBUG
            exMallId = 10008;
#endif
            var configRes = await MallExtentionConfigBusiness.GetMallExtentionConfig(exMallId, "XC_Report");
            var configAPIIDs = JsonConvert.DeserializeObject<Dictionary<long, List<string>>>(configRes.ConfigValue);
            var apiids = configAPIIDs[projectId];
            var endDateTime = DateTime.Parse(endTime);
            var endMonth = endDateTime.ToString("yyyy-MM");

            List<Task> tasks = new List<Task>();

            //获取 累计会员
            var biRequestTotal = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[4],
                StartDate = "2010-01-01",
                EndDate = endTime,
            };

            var biResponseTotal = BIBusiness.BIAPI<XCTotalMemberBIResponse, BIEventRequest>(biRequestTotal);
            tasks.Add(biResponseTotal);

            //获取 新增会员
            var biRequestNew = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[1],
                StartDate = startTime,
                EndDate = endTime,
            };

            var biResponseNew = BIBusiness.BIAPI<XCNewMemberBIResponse, BIEventRequest>(biRequestNew);
            tasks.Add(biResponseNew);

            //获取 活跃会员
            var biRequestActive = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[3],
                StartDate = startTime,
                EndDate = endTime,
            };

            var biResponseActive = BIBusiness.BIAPI<XCActiveMemberBIResponse, BIEventRequest>(biRequestActive);
            tasks.Add(biResponseActive);

            //获取 消费信息
            var biRequestConsume = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[2],
                StartDate = startTime,
                EndDate = endTime,
            };

            var biResponseConsume = BIBusiness.BIAPI<XCMemberConsumeBIResponse, BIEventRequest>(biRequestConsume);
            tasks.Add(biResponseConsume);

            await Task.WhenAll(tasks.ToArray());

            //累计
            foreach (var item in biResponseTotal.Result.table.current.Result)
            {
                var key = item.mallid_dim;
                if (!mallList.ContainsKey(key))
                {
                    mallList.Add(key, new WYMemberMonthReportModel() { MallID = item.mallid_dim, MallName = item.mallname_dim });
                }
                mallList[key].TotalNum = item.distinct_totalcount_25003;
                mallList[key].LastMonthTotalNum = item.distinct_totalcount_25003;
            }

            //新增
            //排序一次，MallID顺序，Month倒序
            biResponseNew.Result.table.current.Result.Sort((a, b) =>
            {
                if (a.mallid_dim == b.mallid_dim)
                {
                    return b.day_dim.CompareTo(a.day_dim);
                }
                return a.mallid_dim.CompareTo(b.mallid_dim);
            });
            foreach (var item in biResponseNew.Result.table.current.Result)
            {
                if (mallId != 0 && item.mallid_dim != mallId)
                {
                    continue;
                }
                var day_dim = item.day_dim.Substring(0, 7);
                var key = day_dim;
                var mall = mallList[item.mallid_dim];
                var months = mallList[item.mallid_dim].MonthDic;
                if (!months.ContainsKey(key))
                {
                    months.Add(key, new WYMemberMonthReportMonthModel() { Month = day_dim, TotalNum = mall.LastMonthTotalNum });
                }
                months[key].NewNum = item.distinct_totalcount_25003;
                if (mall.TotalNum > 0)
                {
                    mall.LastMonthTotalNum = mall.TotalNum - item.distinct_totalcount_25003;
                }
            }
            //活跃
            foreach (var item in biResponseActive.Result.table.current.Result)
            {
                if (mallId != 0 && item.mallid_dim != mallId)
                {
                    continue;
                }
                var day_dim = item.day_dim.Substring(0, 7);
                var key = day_dim;
                var months = mallList[item.mallid_dim].MonthDic;
                if (!months.ContainsKey(key))
                {
                    months.Add(key, new WYMemberMonthReportMonthModel() { Month = day_dim });
                }
                months[key].ActiveNum = item.distinct_totalcount_13001;
                if (months[key].TotalNum > 0)
                {
                    months[key].ActiveRait = Math.Round((double)months[key].ActiveNum / months[key].TotalNum, 2);
                }
            }
            //消费
            foreach (var item in biResponseConsume.Result.table.current.Result)
            {
                if (mallId != 0 && item.mallid_dim != mallId)
                {
                    continue;
                }
                var day_dim = item.day_dim.Substring(0, 7);
                var key = day_dim;
                var months = mallList[item.mallid_dim].MonthDic;
                if (!months.ContainsKey(key))
                {
                    months.Add(key, new WYMemberMonthReportMonthModel() { Month = day_dim });
                }
                months[key].ConsumeUserNum = item.distinct_totalcount_25001.HasValue ? item.distinct_totalcount_25001.Value : 0;
                months[key].ConsumeNum = item.totalcount_25001.HasValue ? item.totalcount_25001.Value : 0;
                months[key].ConsumeMoney = item.payment_amount_sum_25001.HasValue ? item.payment_amount_sum_25001.Value : 0;
                months[key].ConsumeUserPrice = item.custommeasure50_25001.HasValue ? item.custommeasure50_25001.Value : 0;
                months[key].ConsumePrice = item.payment_amount_uniqeavg_25001.HasValue ? item.payment_amount_uniqeavg_25001.Value : 0;
            }

            return mallList.Values.OrderBy(o => o.MallID).ToList();
        }

        public async Task<List<WYMemberMonthReportModel>> WYMemberMonthReportNoMonthData(long projectId, string startTime, string endTime, long mallId = 0)
        {
            // 8，9，10
            var mallList = new Dictionary<long, WYMemberMonthReportModel>();
            //获取配置
            long exMallId = 10653L;
#if DEBUG
            exMallId = 10008;
#endif
            var configRes = await MallExtentionConfigBusiness.GetMallExtentionConfig(exMallId, "XC_Report");
            var configAPIIDs = JsonConvert.DeserializeObject<Dictionary<long, List<string>>>(configRes.ConfigValue);
            var apiids = configAPIIDs[projectId];
            var endDateTime = DateTime.Parse(endTime);
            var endMonth = endDateTime.ToString("yyyy-MM");
            var tasks = new List<Task>();
            //获取 累计会员
            var biRequestTotal = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[4],
                StartDate = "2010-01-01",
                EndDate = endTime,
            };

            var biResponseTotal = BIBusiness.BIAPI<XCTotalMemberBIResponse, BIEventRequest>(biRequestTotal);
            tasks.Add(biResponseTotal);

            //获取 新增会员  8
            var biRequestNew = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[8],
                StartDate = startTime,
                EndDate = endTime,
            };

            var biResponseNew = BIBusiness.BIAPI<XCNewMemberBIResponse, BIEventRequest>(biRequestNew);
            tasks.Add(biResponseNew);

            //获取 活跃会员 9
            var biRequestActive = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[9],
                StartDate = startTime,
                EndDate = endTime,
            };

            var biResponseActive = BIBusiness.BIAPI<XCActiveMemberBIResponse, BIEventRequest>(biRequestActive);
            tasks.Add(biResponseActive);

            //获取 消费信息 10
            var biRequestConsume = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[10],
                StartDate = startTime,
                EndDate = endTime,
            };

            var biResponseConsume = BIBusiness.BIAPI<XCMemberConsumeBIResponse, BIEventRequest>(biRequestConsume);
            tasks.Add(biResponseConsume);

            await Task.WhenAll(tasks.ToArray());

            //累计
            foreach (var item in biResponseTotal.Result.table.current.Result)
            {
                var key = item.mallid_dim;
                if (!mallList.ContainsKey(key))
                {
                    mallList.Add(key, new WYMemberMonthReportModel() { MallID = item.mallid_dim, MallName = item.mallname_dim, MergeMonthData = new WYMemberMonthReportMonthModel() });
                }
                mallList[key].TotalNum = item.distinct_totalcount_25003;
                mallList[key].LastMonthTotalNum = item.distinct_totalcount_25003;
            }

            //新增
            //排序一次，MallID顺序
            biResponseNew.Result.table.current.Result.Sort((a, b) =>
            {
                return a.mallid_dim.CompareTo(b.mallid_dim);
            });

            //开绑卡会员数
            foreach (var item in biResponseNew.Result.table.current.Result)
            {
                //跳过指定商场ID
                if (mallId != 0 && item.mallid_dim != mallId)
                {
                    continue;
                }

                mallList[item.mallid_dim].MergeMonthData.NewNum = item.distinct_totalcount_25003;

            }
            //活跃
            foreach (var item in biResponseActive.Result.table.current.Result)
            {
                if (mallId != 0 && item.mallid_dim != mallId)
                {
                    continue;
                }

                mallList[item.mallid_dim].MergeMonthData.ActiveNum = item.distinct_totalcount_13001;
                if (mallList[item.mallid_dim].TotalNum > 0)
                {
                    mallList[item.mallid_dim].MergeMonthData.ActiveRait = Math.Round((double)mallList[item.mallid_dim].MergeMonthData.ActiveNum / mallList[item.mallid_dim].TotalNum, 2);
                }
            }
            //消费
            foreach (var item in biResponseConsume.Result.table.current.Result)
            {
                if (mallId != 0 && item.mallid_dim != mallId)
                {
                    continue;
                }


                mallList[item.mallid_dim].MergeMonthData.ConsumeUserNum = item.distinct_totalcount_25001.HasValue ? item.distinct_totalcount_25001.Value : 0;
                mallList[item.mallid_dim].MergeMonthData.ConsumeNum = item.totalcount_25001.HasValue ? item.totalcount_25001.Value : 0;
                mallList[item.mallid_dim].MergeMonthData.ConsumeMoney = item.payment_amount_sum_25001.HasValue ? item.payment_amount_sum_25001.Value : 0;
                mallList[item.mallid_dim].MergeMonthData.ConsumeUserPrice = item.custommeasure50_25001.HasValue ? item.custommeasure50_25001.Value : 0;
                mallList[item.mallid_dim].MergeMonthData.ConsumePrice = item.payment_amount_uniqeavg_25001.HasValue ? item.payment_amount_uniqeavg_25001.Value : 0;
            }

            return mallList.Values.OrderBy(o => o.MallID).ToList();
        }

        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYIMSReport()
        {
            return View();
        }
        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYIMSReportDetail(long projectId, string startTime, string endTime)
        {

            return View(await WYIMSReportData(projectId, startTime, endTime));
        }
        [CheckPermission(PermissionList.XCBIReport)]
        public async Task<ActionResult> WYIMSReportExport(long projectId, string startTime, string endTime)
        {
            try
            {
                var mallList = await WYIMSReportData(projectId, startTime, endTime);
                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    //表头格式
                    var _cell = headerRow.CreateCell(0);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("广场名称");
                    _cell = headerRow.CreateCell(1);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("营销类型");
                    _cell = headerRow.CreateCell(2);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("数量");
                    _cell = headerRow.CreateCell(3);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("任务名称");
                    _cell = headerRow.CreateCell(4);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("发送成功人数");
                    _cell = headerRow.CreateCell(5);
                    _cell.CellStyle = cellStyleAllCenter;
                    _cell.SetCellValue("发送权益");
                    //_cell = headerRow.CreateCell(6);
                    //_cell.CellStyle = cellStyleAllCenter;
                    //_cell.SetCellValue("次数");
                    //_cell = headerRow.CreateCell(7);
                    //_cell.CellStyle = cellStyleAllCenter;
                    //_cell.SetCellValue("剩余库存");
                    //_cell = headerRow.CreateCell(8);
                    //_cell.CellStyle = cellStyleAllCenter;
                    //_cell.SetCellValue("促销时间");
                    //_cell = headerRow.CreateCell(9);
                    //_cell.CellStyle = cellStyleAllCenter;
                    //_cell.SetCellValue("促销类型");

                    int nowRowIndex = 1;
                    foreach (var mall in mallList)
                    {
                        int startRow = nowRowIndex;
                        int endRow = nowRowIndex;
                        //var tuans = mall.Value[0];
                        //var promotions = mall.Value[1];
                        //var activitys = mall.Value[2];

                        int cell0RowIndex = nowRowIndex;
                        NPOI.SS.UserModel.IRow row = null;

                        if (mall.Value.Items.Count > 0)
                        {
                            //营销类型
                            int cell1RowIndex = nowRowIndex;

                            //数量
                            int cell2RowIndex = nowRowIndex;
                            foreach (var item in mall.Value.Items)
                            {
                                //var row = sheet.CreateRow(nowRowIndex);
                                //0，1，2都为合并行
                                row = sheet.CreateRow(nowRowIndex);

                                row.CreateCell(0).SetCellValue(mall.Key);
                                row.CreateCell(1).SetCellValue(item.IMSType);
                                row.CreateCell(2).SetCellValue(mall.Value.Num);


                                row.CreateCell(3).SetCellValue(item.PlanName);
                                row.CreateCell(4).SetCellValue(item.SuccessNum);
                                row.CreateCell(5).SetCellValue(item.Type);

                                nowRowIndex++;
                            }
                            //合并单元格
                            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell1RowIndex, nowRowIndex - 1, 1, 1));
                            //合并单元格
                            sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell2RowIndex, nowRowIndex - 1, 2, 2));
                        }
                        //合并单元格
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(cell0RowIndex, nowRowIndex - 1, 0, 0));
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS营销统计 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        public async Task<Dictionary<string, WYIMSReportModel>> WYIMSReportData(long projectId, string startTime, string endTime)
        {
            var data = new Dictionary<string, WYIMSReportModel>();
            //获取配置
            long mallid = 10653L;
#if DEBUG
            mallid = 10008;
#endif
            var configRes = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallid, "XC_Report");
            var configAPIIDs = JsonConvert.DeserializeObject<Dictionary<long, List<string>>>(configRes.ConfigValue);
            var apiids = configAPIIDs[projectId];


            //获取 新增会员
            var biRequest1 = new BIEventRequest()
            {
                ProjectId = projectId,
                APIId = apiids[5],
                StartDate = startTime,
                EndDate = endTime,
            };

            var biResponse1 = await BIBusiness.BIAPI<XCIMSBIResponse, BIEventRequest>(biRequest1);

            var biRequest2 = new BIGetCouponDerivedRequest()
            {
                StartDate = startTime,
                EndDate = endTime,

            };

            foreach (var item in biResponse1.table.current.Result)
            {
                if (!data.ContainsKey(item.mallname_dim))
                {
                    data.Add(item.mallname_dim, new WYIMSReportModel()
                    {
                        MallName = item.mallname_dim,
                        IMSType = "自动营销",
                        Num = 0,
                        Items = new List<WYIMSReportItemModel>(),
                    });
                }
                data[item.mallname_dim].Items.Add(new WYIMSReportItemModel()
                {
                    IMSType = "自动营销",
                    MallName = item.mallname_dim,
                    PlanName = item.plan_name_dim,
                    Type = item.plan_benefit_dim == "未知" ? "无" : item.plan_benefit_dim,
                    SuccessNum = item.distinct_totalcount_27001,
                });
                data[item.mallname_dim].Num++;
            }
            return data;
        }

    }
}