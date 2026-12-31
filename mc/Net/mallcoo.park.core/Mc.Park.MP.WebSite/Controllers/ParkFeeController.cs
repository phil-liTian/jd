using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Service.ContractModel;
//using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Business;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Nest;
using NPOI.HSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ParkFeeController : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        private static ParkFeeInvoiceRepo parkFeeInvoiceRepo = RepositoryContainer.Resolve<ParkFeeInvoiceRepo>();
        private static ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        private static ParkFeeOrderLogRepo_Backup parkFeeOrderLogRepo_Backup = RepositoryContainer.Resolve<ParkFeeOrderLogRepo_Backup>();
        private static ParkFeeRefundOrderRepo parkFeeRefundOrderRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderRepo>();
        private static ParkFeeRefundOrderLogRepo parkFeeRefundOrderLogRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo>();
        private static ParkFeeRefundOrderLogRepo_Backup parkFeeRefundOrderLogRepo_Backup = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo_Backup>();
        private static  string connStringHidden =DBConfig.ParkHidden.ConnString;

        /// <summary>
        /// 停车场缴费订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckVersion("ParkFee", "List")]
        public ActionResult EmptyList()
        {
            return View();
        }

        /// <summary>
        /// 停车场缴费订单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> List()
        {
            //var mall = mallRepo.Get(Identity.MallID);
            //ViewData["isGroup"] = mall != null && mall.GroupID.HasValue; //判断是否是集团
            ViewBag.ParkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID);

            return View();
        }

        /// <summary>
        /// 停车场缴费订单列表(默认为已支付的订单)
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="jsFunc"></param>
        /// <param name="mallID"></param>
        /// <param name="payStatus"></param>
        /// <param name="payType"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="exceptiond">异常种类 -1:全部 0:车场接口异常 1:积分扣减异常 2:停车券核销异常</param>
        /// <param name="pageSize"></param>
        /// <param name="exportType"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> ListView(long? mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            if (userList.Code == 1 && userList.Data != null)
            {
                userId = userList.Data.ID;
            }
            var parkFeeOrderList = await parkFeeOrderRepo.GetList_Extend(mallIds: mallIds, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: pageIndex, pageSize: pageSize);
            var count = await parkFeeOrderRepo.GetCount_Extend(mallIds: mallIds, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.ParkFeeOrderList = parkFeeOrderList;
            ViewBag.pager = pager;

            return View();
        }

        #region 订单导出

        /// <summary>
        /// 停车订单列表导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task ParkFeeOrderExport_V2(long mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "")
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            if (userList.Code == 1 && userList.Data != null)
            {
                userId = userList.Data.ID;
            }
            bool hasPermission = CheckLoginUtil.IsHasPermission(string.Join(",", ParkPermission.SensitiveDataExport), 2);
            //var list = await parkFeeOrderRepo.GetList(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond, pageIndex: 0, pageSize: 0);
            var taskId = await parkFeeOrderRepo.Export_V2(mallIds, startTime, endTime, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus, ParkRefundStatus, ParkOrderStatus, rights, orderRecords, userId, Identity.CMSUser.Name, true, phoneNo, connStringHidden, hasPermission);
            //var res = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId);
            //if (res.Code != 0)
            //{
            //    await Response.WriteAsync("<script>alert('" + res.Description + "');history.go(-1);</script>");
           // }
           //todo写入下载中心
            Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId);
            //var count = await parkFeeOrderRepo.GetCount(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond);

            //if (list != null && list.Count() > 0)
            //{
            //    var title = "停车费订单列表";

            //    //导出Excel文件
            //    string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
             //   DataTable dt = GetParkFeeOrderDataTable(list);
            //    ExcelUtil.ExportDownload(dt, fileName);
            //}
            //else
            //{
            //    Response.Write("<script>alert('没有可以导出的数据');history.go(-1);</script>");
            //    Response.End();
            //}
        }

        #endregion

        #region 订单导出

        /// <summary>
        /// 停车订单列表导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task ParkFeeOrderExport(DateTime? startTime, DateTime? endTime, bool? orderstatus, int? paystatus, int? paytype, string jsFunc, long parkID, string keyword = "", string orderTradeNo = "", string phoneNo = "", int? exceptiond = null, bool isUseMallIdFilter = true, string mids = "")
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            if (!string.IsNullOrWhiteSpace(mids)) mallIds.AddRange(mids.Split(',').ToList().ConvertAll(x => long.Parse(x)));
            var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            if (userList.Code == 1 && userList.Data != null)
            {
                userId = userList.Data.ID;
            }
            //var list = await parkFeeOrderRepo.GetList(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond, pageIndex: 0, pageSize: 0);
            var taskId = await parkFeeOrderRepo.Export(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, paytype: paytype, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond, userName: Identity.CMSUser.Name, uid: Identity.CMSUser.ID, isUseMallIdFilter: isUseMallIdFilter, orderTradeNo: orderTradeNo);
            //var res = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId);
            //if (res.Code != 0)
            //{
            //    await Response.WriteAsync("<script>alert('" + res.Description + "');history.go(-1);</script>");
                
            //}
            //todo  写入下载中心
            Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId);
            //var count = await parkFeeOrderRepo.GetCount(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond);

            //if (list != null && list.Count() > 0)
            //{
            //    var title = "停车费订单列表";

            //    //导出Excel文件
            //    string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
            //    DataTable dt = GetParkFeeOrderDataTable(list);
            //    ExcelUtil.ExportDownload(dt, fileName);
            //}
            //else
            //{
            //    Response.Write("<script>alert('没有可以导出的数据');history.go(-1);</script>");
            //    Response.End();
            //}
        }

        private DataTable GetParkFeeOrderDataTable(List<ParkFeeOrder> list)
        {
            var table = new DataTable();
            table.Columns.Add("停车场", typeof(string));
            table.Columns.Add("卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("缴费编号", typeof(string));
            table.Columns.Add("交易编号", typeof(string));
            table.Columns.Add("对应车牌", typeof(string));
            table.Columns.Add("磁卡/小票", typeof(string));
            table.Columns.Add("停车时长(分钟)", typeof(string));
            table.Columns.Add("缴费时间", typeof(string));
            table.Columns.Add("缴费金额", typeof(string));
            table.Columns.Add("车场结算金额", typeof(string));
            table.Columns.Add("积分", typeof(string));
            table.Columns.Add("积分金额（元）", typeof(string));
            table.Columns.Add("卡劵时长（分钟）", typeof(string));
            table.Columns.Add("卡劵金额（元）", typeof(string));
            table.Columns.Add("补贴时长（分钟）", typeof(string));
            table.Columns.Add("补贴金额（元）", typeof(string));
            table.Columns.Add("权益时长（分钟）", typeof(string));
            table.Columns.Add("权益金额（元）", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("支付状态", typeof(string));
            table.Columns.Add("订单状态", typeof(string));

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["停车场"] = model.ParkName;
                row["卡号"] = model.MemberInfo == null ? "" : model.MemberInfo.CardNo;
                row["手机号"] = model.MemberInfo == null ? "" : model.MemberInfo.Mobile;
                row["缴费编号"] = model.OrderTradeNo;
                row["交易编号"] = model.PaymentPlatformTradeNo;
                row["对应车牌"] = model.PlateNo;
                row["磁卡/小票"] = model.Barcode;
                row["停车时长（分钟）"] = model.ParkingMinutes.ToString();
                row["缴费时间"] = model.PayTime.HasValue ? model.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["缴费金额"] = (model.OrderPrice / 100.0).ToString();
                row["车场结算金额"] = (model.ParkingFee / 100.0).ToString();
                row["积分"] = model.Bonus;
                row["积分金额（元）"] = (model.BonusAmountOffset / 100.0).ToString();
                row["卡劵时长（分钟）"] = model.CouponTimeOffset;
                row["卡劵金额（元）"] = (model.CouponAmountOffset / 100.0).ToString();
                row["补贴时长（分钟）"] = model.MallTimeOffset;
                row["补贴金额（元）"] = (model.MallAmountOffset / 100.0).ToString();
                row["权益时长（分钟）"] = model.MemberRightTimeOffset;
                row["权益金额（元）"] = (model.MemberRightAmountOffset / 100.0).ToString();
                row["支付方式"] = model.OrderPrice == 0 ? "积分、券抵扣" : DataDict.PayTypeDict[model.PayType];
                row["创建时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["支付状态"] = DataDict.PayOrderStatusDict[model.OrderStatus];
                row["订单状态"] = (model.OrderStatus == Enum.PayOrderStatus.Payed && model.ExternCallStatus == ExternCallStatus.Success && model.VerifyStatus == Mc.Park.Enum.VerifyStatus.VerifySuccess ? "正常" : "失败");
                table.Rows.Add(row);
            }

            return table;
        }


        #region 停车订单列表导出(定制， 恒隆)
        /// <summary>
        /// 停车订单列表导出(定制， 恒隆)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public ActionResult ParkFeeOrderExportV1()
        {
            return View();
        }

        /// <summary>
        /// 停车订单列表导出(定制， 恒隆)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<FileResult> DoParkFeeOrderExportV1(DateTime? startTime, DateTime? endTime, bool? orderstatus, int? paystatus, int? paytype, string jsFunc, long parkID, string keyword = "", string phoneNo = "", int? exceptiond = null, bool isUseMallIdFilter = true, string mids = "")
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            if (!string.IsNullOrWhiteSpace(mids)) mallIds.AddRange(mids.Split(',').ToList().ConvertAll(x => long.Parse(x)));
            var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            if (userList.Code == 1 && userList.Data != null)
            {
                userId = userList.Data.ID;
            }

            var list = await parkFeeOrderRepo.GetList(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond, pageIndex: 0, pageSize: 0);
            if (list != null && list.Count() > 0)
            {
                var title = "停车费订单列表";

                //导出Excel文件
                //string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
                //DataTable dt = GetParkFeeOrderDataTableV1(list);
                //ExcelUtil.ExportDownload(dt, fileName);
                var workbook = GenerateExcelFile("ParkFeeOrder", new List<string>() {
                    "订单号",
                    "支付方式",
                    "票据",
                    "车牌号",
                    "支付类型",
                    "付费时间",
                    "实收金额",
                    "平台订单号",
                    "物业公司",
                    "微信OPEN_ID",
                }, list);
                // 写入到客户端 
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                workbook.Write(ms);
                ms.Seek(0, SeekOrigin.Begin);
                return File(ms, "application/vnd.ms-excel", string.Format("{0}.xls", title));
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据');history.go(-1);</script>");
                return null;
            }
        }

        private DataTable GetParkFeeOrderDataTableV1(List<ParkFeeOrder> list)
        {
            var table = new DataTable();
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("票据", typeof(string));
            table.Columns.Add("车牌号", typeof(string));
            table.Columns.Add("支付类型", typeof(string));
            table.Columns.Add("付费时间", typeof(string));
            table.Columns.Add("实收金额", typeof(decimal));
            table.Columns.Add("平台订单号", typeof(string));
            table.Columns.Add("物业公司", typeof(string));
            table.Columns.Add("微信OPEN_ID", typeof(string));

            //var mall = mallRepo.Get(Identity.MallID);
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = Identity.MallID });

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["订单号"] = model.FeeID;
                row["支付方式"] = !string.IsNullOrWhiteSpace(model.Barcode) ? "1.车票" : !string.IsNullOrWhiteSpace(model.PlateNo) ? "2.车牌" : "";
                row["票据"] = !string.IsNullOrWhiteSpace(model.Barcode) ? model.Barcode : "";
                row["车牌号"] = !string.IsNullOrWhiteSpace(model.PlateNo) ? model.PlateNo : "";
                row["支付类型"] = model.OrderPrice == 0 ? "1.微信" : DataDict.PayTypeDict[model.PayType].IndexOf("微信") > -1 ? "1.微信" : DataDict.PayTypeDict[model.PayType].IndexOf("支付宝") > -1 ? "2.支付宝" : "";
                row["付费时间"] = model.PayTime.HasValue ? model.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["实收金额"] = (decimal)model.OrderPrice / (decimal)100.0;
                row["平台订单号"] = !string.IsNullOrWhiteSpace(model.PaymentPlatformTradeNo) ? model.PaymentPlatformTradeNo : "";
                row["物业公司"] = mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "";
                row["微信OPEN_ID"] = !string.IsNullOrWhiteSpace(model.OpenId) ? model.OpenId : "";
                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 生成Excel文件
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="FieldNames"></param>
        /// <param name="DisplayFieldNames"></param>
        /// <param name="data"></param>
        /// <param name="fileName"></param>
        private HSSFWorkbook GenerateExcelFile(string collectionName, List<string> FieldNames, List<ParkFeeOrder> data)
        {
            var workbook = new HSSFWorkbook();
            var worksheet = workbook.CreateSheet(collectionName);
            worksheet.DefaultColumnWidth = 5 * 4;
            worksheet.DefaultRowHeight = 19 * 20;

            var row = worksheet.CreateRow(0);
            NPOI.SS.UserModel.ICell cell = null;
            FieldNames.ForEach(x =>
            {
                cell = row.CreateCell(FieldNames.IndexOf(x));
                cell.SetCellValue(x);
            });
            //var mall = mallRepo.Get(Identity.MallID);
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = Identity.MallID });

            data.ForEach(x =>
            {
                row = worksheet.CreateRow(data.IndexOf(x) + 1);
                FieldNames.ForEach(y =>
                {
                    cell = row.CreateCell(FieldNames.IndexOf(y));
                    try
                    {
                        switch (FieldNames.IndexOf(y))
                        {
                            case 0:
                                cell.SetCellValue(x.FeeID);
                                break;
                            case 1:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.Barcode) ? "1.车票" : !string.IsNullOrWhiteSpace(x.PlateNo) ? "2.车牌" : "");
                                break;
                            case 2:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.Barcode) ? x.Barcode : "");
                                break;
                            case 3:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.PlateNo) ? x.PlateNo : "");
                                break;
                            case 4:
                                cell.SetCellValue(x.OrderPrice == 0 ? "1.微信" : DataDict.PayTypeDict[x.PayType].IndexOf("微信") > -1 ? "1.微信" : DataDict.PayTypeDict[x.PayType].IndexOf("支付宝") > -1 ? "2.支付宝" : "");
                                break;
                            case 5:
                                cell.SetCellValue(x.PayTime.HasValue ? x.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                                break;
                            case 6:
                                cell.SetCellValue((double)((decimal)x.OrderPrice / (decimal)100.0));
                                break;
                            case 7:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.PaymentPlatformTradeNo) ? x.PaymentPlatformTradeNo : "");
                                break;
                            case 8:
                                cell.SetCellValue(mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "");
                                break;
                            case 9:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.OpenId) ? x.OpenId : "");
                                break;
                            default:
                                cell.SetCellValue("");
                                break;
                        }
                    }
                    catch (Exception)
                    {
                        cell.SetCellValue("");
                    }
                });
            });

            return workbook;
        }
        #endregion
        #endregion


        #region 停车费发票
        /// <summary>
        /// 发票列表
        /// </summary>
        /// <returns></returns>
        [CheckVersion("ParkFee", "InvoiceList")]
        public ActionResult EmptyInvoiceList()
        {
            return View();
        }

        /// <summary>
        /// 发票列表
        /// </summary>
        /// <returns></returns>
        public ActionResult InvoiceList()
        {
            return View();
        }

        /// <summary>
        /// 发票验证-快捷方式
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        public ActionResult InvoiceVerifyFast()
        {
            return View();
        }

        /// <summary>
        /// 发票列表集合
        /// </summary>
        /// <param name="applyStartTime">申领时间（start）</param>
        /// <param name="applyEndTime">申领时间（end）</param>
        /// <param name="getStartTime">领取时间（start）</param>
        /// <param name="getEndTime">领取时间（end）</param>
        /// <param name="isGetInvoice"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        [HttpPost]
        public async Task<ActionResult> InvoiceListView(DateTime? applyStartTime, DateTime? applyEndTime, DateTime? getStartTime, DateTime? getEndTime, bool? isGetInvoice, string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var parkFeeInvoiceList = await parkFeeInvoiceRepo.GetList(mallID: Identity.MallID, applyStartTime: applyStartTime, applyEndTime: applyEndTime, getStartTime: getStartTime, getEndTime: getEndTime, isGetInvoice: isGetInvoice, keyword: keyword, pageIndex: pageIndex, pageSize: pageSize);
            var count = await parkFeeInvoiceRepo.GetCount(mallID: Identity.MallID, applyStartTime: applyStartTime, applyEndTime: applyEndTime, getStartTime: getStartTime, getEndTime: getEndTime, isGetInvoice: isGetInvoice, keyword: keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.ParkFeeInvoiceList = parkFeeInvoiceList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 发票列表集合
        /// </summary>
        /// <param name="applyStartTime">申领时间（start）</param>
        /// <param name="applyEndTime">申领时间（end）</param>
        /// <param name="getStartTime">领取时间（start）</param>
        /// <param name="getEndTime">领取时间（end）</param>
        /// <param name="isGetInvoice"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        public async Task InvoiceExport(DateTime? applyStartTime, DateTime? applyEndTime, DateTime? getStartTime, DateTime? getEndTime, bool? isGetInvoice, string keyword)
        {
            var list = await parkFeeInvoiceRepo.GetList(mallID: Identity.MallID, applyStartTime: applyStartTime, applyEndTime: applyEndTime, getStartTime: getStartTime, getEndTime: getEndTime, isGetInvoice: isGetInvoice, keyword: keyword, pageIndex: 0, pageSize: 0);
            if (list != null && list.Count() > 0)
            {
                var title = "发票领取记录";

                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
                DataTable dt = GetDataTable(list);
                ExcelUtil.ExportDownload(dt, fileName);
            }
            else
            {
                Response.StatusCode = 200;
                await Response.WriteAsync("<script>alert('没有可以导出的数据');history.go(-1);</script>");
                return;
            }
        }
        private DataTable GetDataTable(List<ParkFeeInvoice> list)
        {
            var table = new DataTable();
            table.Columns.Add("发票编号", typeof(string));
            table.Columns.Add("发票金额(元)", typeof(string));
            table.Columns.Add("申领时间", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("领取时间", typeof(string));
            table.Columns.Add("状态", typeof(string));

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["发票编号"] = model.VCode;
                row["发票金额(元)"] = model.Price / 100.0;
                row["申领时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["会员卡号"] = model.ApplicantCardNo;
                row["手机号"] = model.ApplicantMobile;
                row["领取时间"] = model.GetInvoiceTime.HasValue ? model.GetInvoiceTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["状态"] = model.IsGetInvoice ? "已领取" : "未领取";
                table.Rows.Add(row);
            }
            return table;
        }


        /// <summary>
        /// 普通验证
        /// </summary>
        /// <param name="vcode"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        [HttpPost]
        public async Task<ActionResult> SPDoInvoiceVerify(long mallID,string vcode)
        {
            var parkFeeInvoice = await parkFeeInvoiceRepo.GetByMallDAndVCode(mallID,vcode);
            if (parkFeeInvoice != null)
            {
                if (parkFeeInvoice.IsGetInvoice)
                {
                    return Json(new { success = false, err = string.Format("该发票已被领取") });
                }

                //更新发票
                parkFeeInvoice.GetInvoiceTime = DateTime.Now;
                parkFeeInvoice.Operator = Identity.CMSUser.Name;
                parkFeeInvoice.OperatorID = Identity.CMSUser.ID;
                parkFeeInvoice.IsGetInvoice = true;

                await parkFeeInvoiceRepo.UpdateOneAsync(x => x.ID == parkFeeInvoice.ID, parkFeeInvoice);
                return Json(new { success = true, invoice = parkFeeInvoice, err = "领取成功" });
            }

            return Json(new { success = false, err = "发票领取异常" });
        }

        /// <summary>
        /// 发票验证(快捷验证/二维码)	
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="vcode"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        [HttpPost]
        public async Task<ActionResult> DoInvoiceVerify(long mallId, string vcode)
        {
            string type = string.Empty;
            vcode = QrCodeBLL.GetCodeFromQr(vcode, out type);

            var parkFeeInvoice = await parkFeeInvoiceRepo.GetByMallDAndVCode(mallId, vcode);

            if (parkFeeInvoice != null)
            {
                if (parkFeeInvoice.IsGetInvoice == true)
                {
                    return Json(new { success = false, err = string.Format("该发票已被领取") });
                }

                //更新发票
                parkFeeInvoice.GetInvoiceTime = DateTime.Now;
                parkFeeInvoice.Operator = Identity.CMSUser.Name;
                parkFeeInvoice.OperatorID = Identity.CMSUser.ID;
                parkFeeInvoice.IsGetInvoice = true;

                await parkFeeInvoiceRepo.UpdateOneAsync(x => x.ID == parkFeeInvoice.ID, parkFeeInvoice);

                return Json(new { success = true, invoice = parkFeeInvoice, err = "领取成功" });
            }

            return Json(new { success = false, err = "请输入正确的验证码" });
        }

        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> LogView(string orderTradeNo, DateTime? date = null)
        {
            //DateTime deadline = DateTime.Parse("2019-03-07 00:00:00");//订单日志备份出去了一部分，时间就是2019-03-07 00：00：00，所以老的日志要从备份库中获取
            //if (date.HasValue && date >= deadline)
            //{
            //    ViewBag.OrderLogList = await parkFeeOrderLogRepo.GetListAsync(x => x.OrderTradeNo == orderTradeNo, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
            //}
            //else
            //{//该日期之前的从备份中取
            //    ViewBag.OrderLogList = await parkFeeOrderLogRepo_Backup.GetListAsync(x => x.OrderTradeNo == orderTradeNo, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
            //}
            //return View();

            //改成全部从备份库中取数据
            ViewBag.OrderLogList = await parkFeeOrderLogRepo_Backup.GetListAsync(x => x.OrderTradeNo == orderTradeNo, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
            return View();
        }

        public async Task<ActionResult> RefundView(string orderTradeNo)
        {
            var refundOrder = await parkFeeRefundOrderRepo.GetAsync(x => x.OrderTradeNo == orderTradeNo);
            ViewBag.RefundOrder = refundOrder;
            ViewBag.PayLink = string.Format("https://pay.mp{0}.mallcoo.cn/RefundOrder/List/?mallID={1}&groupID=3&orderno={2}", GetPlaceHolder(), refundOrder.MallID, orderTradeNo);
            ViewBag.RefundOrderLog = await parkFeeRefundOrderLogRepo_Backup.GetListAsync(x => x.RefundOrderID == refundOrder.ID && x.MallID == refundOrder.MallID);

            return View();
        }
        #endregion

        #region 服务台缴费
        /// <summary>
        /// 服务台缴费
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> PaymentService(long id)
        {
            var park = await parkRepo.GetAsync(id);
            ViewBag.Park = park;
            return View();
        }

        /// <summary>
        /// 服务台缴费详情
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        public async Task<ActionResult> PaymentServiceView(long? mallID, long parkID, string plateNo, string cardNo = "", string mobile = "")
        {
            //获取停车费信息
            var parkFeeDetails = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeBackStageAsync(new Service.ContractModel.GetParkFeeRequest()
            {
                MallID = Identity.MallID,
                ParkID = parkID,
                PlateNo = plateNo,
                CardNo = cardNo,
                Mobile = mobile,
                PayType = 1001, //(int)Mall.Enum.PayType.Cash
            });
            if (parkFeeDetails.Data == null || parkFeeDetails.Code != 1)
                return Json(new { success = false, code = parkFeeDetails.Code });
            ViewBag.parkFeeDetails = parkFeeDetails;
            return View();
        }

        /// <summary>
        /// 服务台支付
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="totalFee"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        public async Task<ActionResult> Payment(long? mallID, long parkID, string plateNo, double totalFee, string cardNo = "", string mobile = "")
        {
            //支付生成订单
            var parkOrder = await Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeBackStageAsync(new Service.ContractModel.GetParkOrderRequest()
            {
                MallID = Identity.MallID,
                CardNo = cardNo,
                Mobile = mobile,
                ParkID = parkID,
                PayType =  1001, //(int)Mall.Enum.PayType.Cash, 新增服务台缴费方式
                PlateNo = plateNo,
                Barcode = "",
            });

            var parkingTotalFee = parkOrder.Data.ParkingTotalFee;//总车费
            var needPayAmount = parkOrder.Data.NeedPayAmount;//当前应付车费
            var orderTradeNo = parkOrder.Data.OrderTradeNo;//订单编号

            if (parkingTotalFee != totalFee)
                return Json(new { success = true, parkingTotalFee = parkingTotalFee, needPayAmount = needPayAmount, err = "总停车费有变动" });

            //支付回调
            var PayParkFeeNotify = await Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeNotifyAsync(new Service.ContractModel.GetPayParkFeeRequest()
            {
                OrderTradeNo = orderTradeNo,
                OrderPrice = needPayAmount,
                PayType = 1001, //(int)Mall.Enum.PayType.Cash, 新增服务台缴费方式
                PaymentPlatformTradeNo = ""
            });
            if (PayParkFeeNotify.Code != 1)
                return Json(new { success = false, err = PayParkFeeNotify.Message });
            return Json(new { success = false, err = "完成,该车辆可以出场" });
        }
        #endregion
    }
}