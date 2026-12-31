using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Entity.Survey;
using Mc.Content.Enum;
using Mc.Content.ViewModel.Sales;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using System.Data;
using System.Net;
using System.Text;

namespace Mc.Content.MP.WebSite.Util
{
    public class ExcelUtil
    {

        #region 下载销售数据

        /// <summary>
        /// 下载销售数据
        /// </summary>
        /// <param name="mallMemberList"></param>
        /// <returns></returns>
        public static DataTable GetSalesDataDataTable(IEnumerable<SalesData> list)
        {
            Func < List < string >, string > urlList = x => {
                if (x == null || x.Count <= 0)
                {
                    return "";
                }
                string str = "";
                if (x.Count == 1)
                {
                    return Mc.Web.Util.ImageUtility.GetPhotoByUrl(x[0], 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                }
                foreach (var y in x)
                {
                    str += Mc.Web.Util.ImageUtility.GetPhotoByUrl(y, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase)+ "   \n";
                }
                return str;
            };

            DataTable dt = new DataTable();
            dt.Columns.Add("收入日期", typeof(string));
            dt.Columns.Add("商户ID", typeof(string));
            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("收银类别", typeof(string));
            dt.Columns.Add("金额（元）", typeof(string));
            dt.Columns.Add("笔数", typeof(string));
            dt.Columns.Add("上报时间", typeof(string));
            dt.Columns.Add("审核状态", typeof(string));
            dt.Columns.Add("营业时间", typeof(string));
            dt.Columns.Add("销售单", typeof(string));

            try
            {
                if (list != null && list.Count() > 0)
                {
                    foreach (var data in list)
                    {
                        var approveStatus = "";
                        switch (data.ApproveStatus)
                        {
                            case ApproveStatus.Approving:
                                approveStatus = "待审核";
                                break;
                            case ApproveStatus.Approved:
                                approveStatus = "已审核";
                                break;
                            case ApproveStatus.Reject:
                                approveStatus = "已驳回";
                                break;
                        }
                            
                        DataRow dr = dt.NewRow();
                        dr["收入日期"] = data.IncomeDate.ToString("yyyy-MM-dd");
                        dr["商户ID"] = data.ShopID;
                        dr["商户名称"] = data.ShopName;
                        dr["收银类别"] = data.CashType;
                        dr["金额（元）"] = data.IncomeAmount.ToString("N");
                        dr["笔数"] = data.IncomeCount;
                        dr["上报时间"] = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        dr["审核状态"] = approveStatus;
                        var businessTime = "";
                        if (data.BusinessStartTime.HasValue && data.BusinessStartTime.HasValue) 
                        {
                            businessTime = data.BusinessStartTime.Value.ToString().Substring(0, data.BusinessStartTime.Value.ToString().Length - 3) + "-" + data.BusinessEndTime.Value.ToString().Substring(0, data.BusinessEndTime.Value.ToString().Length - 3);
                        }
                        dr["营业时间"] = businessTime;
                        dr["销售单"] = urlList(data.Photos);
                      dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }

        public static DataTable GetSalesDataV2ListDataTable(List<ShopSalesDataModel> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("楼层", typeof(string));
            dt.Columns.Add("铺位号", typeof(string));
            dt.Columns.Add("交易日期", typeof(string));
            dt.Columns.Add("上报时间", typeof(string));
            dt.Columns.Add("上报状态", typeof(string));

            try
            {
                if (list != null && list.Count() > 0)
                {
                    foreach (var data in list)
                    {
                        var approveStatus = "未上报";
                        switch (data.ApproveStatus)
                        {
                            case 1:
                                approveStatus = "已上报";
                                break;
                        }

                        DataRow dr = dt.NewRow();
                        dr["商户名称"] = data.ShopName;
                        dr["楼层"] = data.FloorName;
                        dr["铺位号"] = data.DoorNo;
                        dr["交易日期"] = data.IncomeDate.HasValue? data.IncomeDate.Value.ToString("yyyy-MM-dd"):"";
                        dr["上报时间"] = data.CreateTime.HasValue? data.CreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):"";
                        dr["上报状态"] = approveStatus;
                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }

        public static DataTable GetSalesDataV2DataListDataTable(List<Shop> list,List<ShopSalesDataModel> saleDataList, DateTime startTime, DateTime endTime,int type)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("楼层", typeof(string));
            dt.Columns.Add("铺位号", typeof(string));
            if (type == 1)
            {
                for (DateTime t = startTime; t <= endTime; t = t.AddDays(1))
                {
                    dt.Columns.Add(t.ToString("yyyy-MM-dd"), typeof(string));
                }
            } else if (type == 2) {
                dt.Columns.Add("未上报日期", typeof(string));
            }

            try
            {
                if (list != null && list.Count() > 0)
                {
                    foreach (var data in list)
                    {

                        DataRow dr = dt.NewRow();
                        dr["商户名称"] = data.Name;
                        dr["楼层"] = data.ShopFloorList != null && data.ShopFloorList.Count > 0 ? data.ShopFloorList[0].FloorName : "";
                        dr["铺位号"] = data.ShopFloorList != null && data.ShopFloorList.Count > 0 ? data.ShopFloorList[0].DoorNo : "";
                        if (type == 1)
                        {
                            for (DateTime t = startTime; t <= endTime; t = t.AddDays(1))
                            {
                                var status = "";
                                var saleData = saleDataList.Where(x => x.ShopID == data.ID && x.IncomeDate >= t && x.IncomeDate <= t.AddDays(1).AddMilliseconds(-1)).ToList();
                                if (saleData != null && saleData.Count > 0)
                                {
                                    status = "已上报";
                                }
                                else
                                {
                                    status = "未上报";
                                }
                                dr[t.ToString("yyyy-MM-dd")] = status;
                            }
                        } else if (type == 2) {

                            var dateStr = "";
                            for (DateTime t = startTime; t <= endTime; t = t.AddDays(1))
                            {
                                var salesDataList = saleDataList.Where(x => x.ShopID == data.ID && x.IncomeDate >= t && x.IncomeDate <= t.AddDays(1).AddMilliseconds(-1)).ToList();
                                if (salesDataList != null && salesDataList.Count > 0)
                                {

                                }
                                else
                                {
                                    dateStr = dateStr + t.ToString("MM-dd") + "、";

                                }

                            }
                            if (dateStr.Length > 1)
                            {
                                dateStr = dateStr.ToString().Substring(0, dateStr.Length - 1);
                            }
                            dr["未上报日期"] = dateStr;
                        }
                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }

        public static DataTable GetSalesDataDailyV2ListDataTable(List<SalesDataModel> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商户ID", typeof(string));
            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("楼层", typeof(string));
            dt.Columns.Add("铺位号", typeof(string));
            dt.Columns.Add("业态", typeof(string));
            dt.Columns.Add("上报时间", typeof(string));
            dt.Columns.Add("交易日期", typeof(string));
            dt.Columns.Add("收银类别", typeof(string));
            dt.Columns.Add("上报总金额(元)", typeof(string));
            dt.Columns.Add("上报单数", typeof(string));
            dt.Columns.Add("审核状态", typeof(string));
            dt.Columns.Add("自动审核", typeof(string));
            dt.Columns.Add("营业时间", typeof(string));
            dt.Columns.Add("备注说明", typeof(string));

            try
            {
                if (list != null && list.Count() > 0)
                {
                    foreach (var data in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商户ID"] = data.ShopID;
                        dr["商户名称"] = data.ShopName;
                        dr["楼层"] = data.FloorName;
                        dr["铺位号"] = data.DoorNo;
                        dr["业态"] = data.CommercialTypeName;
                        dr["上报时间"] = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        dr["交易日期"] = data.IncomeDate.ToString("yyyy-MM-dd");
                        dr["收银类别"] = data.CashType;
                        dr["上报总金额(元)"] = data.IncomeAmount;
                        dr["上报单数"] = data.IncomeCount;
                        dr["审核状态"] = data.ApproveStatus.GetDesc();
                        var autoApproved = "";
                        if (data.AutoApproved == 1)
                        {
                            autoApproved = "否";
                        }
                        else if (data.AutoApproved == 2)
                        {
                            autoApproved = "是";
                        }
                        dr["自动审核"] = autoApproved;
                        var BusinessHours = "";
                        if (data.BusinessStartTime.HasValue && data.BusinessEndTime.HasValue)
                        {
                            BusinessHours = data.BusinessStartTime.Value.ToString().Substring(0, data.BusinessStartTime.Value.ToString().Length - 3) + "-" + data.BusinessEndTime.Value.ToString().Substring(0, data.BusinessEndTime.Value.ToString().Length - 3);
                        }
                        dr["营业时间"] = BusinessHours;
                        dr["备注说明"] = data.Remark;

                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }

        public static DataTable GetApprovedDataListDataTable(List<SalesDataModel> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商户ID", typeof(string));
            dt.Columns.Add("商户自定义编号", typeof(string));
            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("楼层", typeof(string));
            dt.Columns.Add("铺位号", typeof(string));
            dt.Columns.Add("业态", typeof(string));
            dt.Columns.Add("上报时间", typeof(string));
            dt.Columns.Add("交易日期", typeof(string));
            dt.Columns.Add("收银类别", typeof(string));
            dt.Columns.Add("上报总金额(元)", typeof(string));
            dt.Columns.Add("上报单数", typeof(string));
            dt.Columns.Add("营业时间", typeof(string));
            dt.Columns.Add("备注说明", typeof(string));
            dt.Columns.Add("自动审核", typeof(string));

            try
            {
                if (list != null && list.Count() > 0)
                {
                    foreach (var data in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商户ID"] = data.ShopID;
                        dr["商户自定义编号"] = data.ShopCode;
                        dr["商户名称"] = data.ShopName;
                        dr["楼层"] = data.FloorName;
                        dr["铺位号"] = data.DoorNo;
                        dr["业态"] = data.CommercialTypeName;
                        dr["上报时间"] = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        dr["交易日期"] = data.IncomeDate.ToString("yyyy-MM-dd");
                        dr["收银类别"] = data.CashType;
                        dr["上报总金额(元)"] = data.IncomeAmount;
                        dr["上报单数"] = data.IncomeCount;
                        var autoApproved = "";
                        if (data.AutoApproved == 1)
                        {
                            autoApproved = "否";
                        }
                        else if (data.AutoApproved == 2)
                        {
                            autoApproved = "是";
                        }
                        dr["自动审核"] = autoApproved;
                        var BusinessHours = "";
                        if (data.BusinessStartTime.HasValue && data.BusinessEndTime.HasValue)
                        {
                            BusinessHours = data.BusinessStartTime.Value.ToString().Substring(0, data.BusinessStartTime.Value.ToString().Length - 3) + "-" + data.BusinessEndTime.Value.ToString().Substring(0, data.BusinessEndTime.Value.ToString().Length - 3);
                        }
                        dr["营业时间"] = BusinessHours;
                        dr["备注说明"] = data.Remark;

                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }
        #endregion




        #region 下载EXCEL
        /// <summary>
        /// 下载EXCEL
        /// </summary>
        /// <param name="Fname"></param>
        /// <param name="Printer"></param>
        public static void ExportFile(string Fname, string Printer)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var encoding = Encoding.GetEncoding("GB2312");
            var httpContext = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;
            var fileName = $"{Fname}.xls";
            var userAgent = httpContext.Request.Headers["User-Agent"].ToString().ToLower();
            var contentDisposition = userAgent.Contains("firefox") ?
                $"attachment; filename*=UTF-8''{WebUtility.UrlEncode(fileName)}" :
                $"attachment; filename={WebUtility.UrlEncode(fileName)}";

            httpContext.Response.ContentType = "application/vnd.ms-excel;charset=gb2312";
            httpContext.Response.Headers.Add("Content-Encoding", "GB2312");
            httpContext.Response.Headers.Add("Content-Disposition", contentDisposition);

            var contentBuilder = new StringBuilder();
            contentBuilder.AppendLine("<meta http-equiv='Content-Type' content='text/html; charset=gb2312'>");
            contentBuilder.AppendLine(Printer); // Assuming Printer contains the HTML content to output

            var contentBytes = encoding.GetBytes(contentBuilder.ToString());

            httpContext.Response.Body.WriteAsync(contentBytes, 0, contentBytes.Length).Wait();

        }

        //下载为XSL格式
        /// <summary>
        ///  生在Excel文件 
        /// </summary>
        /// <param name="data">DataTalbe</param>
        /// <param name="Title">下载文件名称、表名称</param>
        public static async void ExportDownload(DataTable data, string Title)
        {

            //string[] Headers = System.Web.HttpContext.Current.Request.Form["ExportNames"].Split(',');
            if (data == null || data.Rows.Count <= 0)
            {
                var httpContext = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;

              await  httpContext.Response.WriteAsync("<script>alert('抱歉！当前查询暂时没有相关数据！');history.back();</script>");
            }
            string cols = "";
            for (int i = 0; i < data.Columns.Count; i++)
            {
                cols += "," + data.Columns[i].Caption.ToString();
            }
            if (cols.Length == 0) return;
            cols = cols.Substring(1);
            string[] Headers = cols.Split(',');



            StringBuilder Printer = new StringBuilder();
            //Printer.Append("<table border='1' width='100%'><tr height='40'><td align='center' colspan='" + (Headers.Length + 1) + "'>" + Title + "</td></tr><tr><td>序号</td>");
            Printer.Append("<table border='1' width='100%'><tr>");
            for (int i = 0; i < Headers.Length; i++)
            {
                Printer.Append("<td>" + Headers[i].ToString() + "</td>");
            }
            Printer.Append("</tr>");
            int j = 1;
            foreach (DataRow dr in data.Rows)
            {
                // Printer.Append("<tr><td>" + j.ToString() + "</td>"); 不显示序号
                j++;
                for (int i = 0; i < Headers.Length; i++)
                {
                    string sField = dr[i].ToString();
                    string _FieldType = data.Columns[i].DataType.ToString();
                    if (_FieldType == "System.Decimal" || _FieldType == "System.Int16")
                    {
                        Printer.Append("<td >" + sField + "</td>");
                    }
                    else if (_FieldType == "System.DateTime")
                    {
                        Printer.Append("<td style='vnd.ms-excel.numberformat:yyyy-M-dd'>" + sField + "</td>");
                    }
                    else
                    {
                        Printer.Append("<td style='vnd.ms-excel.numberformat:@'>" + sField + "</td>");
                    }
                }
                Printer.Append("</tr>");
            }
            Printer.Append("</table>");
            data.Dispose();
            data = null;
            ExportFile(Title, Printer.ToString());
        }
        #endregion





        #region 导出问卷领奖记录

        public static DataTable GetAwardExcelDataTable(IEnumerable<AwardRecord> list)
        {
            //用户昵称、手机号、会员卡号、领取时间、领券状态、积分领取状态、抽奖机会领取状态
            DataTable dt = new DataTable();
            dt.Columns.Add("用户昵称", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("领取时间", typeof(string));
            dt.Columns.Add("领券状态", typeof(string));
            dt.Columns.Add("积分领取状态", typeof(string));
            dt.Columns.Add("抽奖机会领取状态", typeof(string));

            if (list != null && list.Count() > 0)
            {
                foreach (var data in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户昵称"]=data.NickName;
                    dr["手机号"]=data.Mobile;
                    dr["会员卡号"]=data.CardNo;
                    dr["领取时间"]=data.CreateTime;
                    dr["领券状态"]= data.IsVoucherSuccess == 1 ? "成功" : data.IsVoucherSuccess == -1 ? "失败" : "";
                    dr["积分领取状态"]= data.IsBonusSuccess == 1 ? "成功" : data.IsBonusSuccess == -1 ? "失败" : "";
                    dr["抽奖机会领取状态"]= data.IsLotterySuccess == 1 ? "成功" : data.IsLotterySuccess == -1 ? "失败" : "";
                    dt.Rows.Add(dr);
                }
            }

            return dt;

        }



        #endregion

    }
}