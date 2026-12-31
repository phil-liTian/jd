using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Gift.MP.Business;
using Mc.Gift.MP.WebSite.Areas.Gift.Models;
using System.Configuration;
using Mc.Mall.Code;
using MongoDB.Bson;
using System.Data;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using System.IO;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    [CheckPermission(PermissionList.RefundOrderList)]
    public class RefundOrderController : BaseController
    {
        #region 订单列表
        /// <summary>
        /// 获取退单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult List(long mallID, string mobile = "",string orderNo="", int? refundOrderStatus=null )
        {
            ViewBag.Mobile = mobile;
            ViewBag.OrderNo = orderNo;
            ViewBag.RefundOrderStatus = refundOrderStatus;
            return View();
        }
        /// <summary>
        /// 获取退单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(RefundOrderSearchModel request)
        {
            if (request.endTime.HasValue)
            {
                request.endTime = request.endTime.Value.AddDays(1);
            }
            if (request.refundEndTime.HasValue)
            {
                request.refundEndTime = request.refundEndTime.Value.AddDays(1);
            }
            var orderlist = await RefundOrderBusiness.GetRefundOrderList(request.mallId, request.startTime, request.endTime, request.keyWord, request.refundStartTime, request.refundEndTime, request.refundNo, request.orderNo, request.mobile, request.giftPayType, request.status,request.pageIndex,request.pageSize);
            ViewBag.pager = new Pager().GetJumperForAjax(request.pageIndex, request.pageSize, (int)orderlist.Item1, request.jsFunc + "({0})");
            ViewBag.MallID = request.mallId;
            return PartialView("ListView", ReplaceWithSpecialChars(orderlist.Item2));
        }
        /// <summary>
        /// 手动处理
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> UpdateRefundOrder(long mallId, long rid, int type)
        {
            if (!CheckMallPermission(mallId))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            var res = await RefundOrderBusiness.UpdateRefundOrder(mallId, rid, type);
            return JsonResult(new { success = res.Item1, message = res.Item2 });
        }

        /// <summary>
        /// 标记状态
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> MarkStatus(long mallId, long refundId, string operationDesc,DateTime refundTime)
        {
            if (!CheckMallPermission(mallId))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            var res = await RefundOrderBusiness.MarkStatus(mallId, refundId, Identity.CMSUser.ID, Identity.CMSUser.Name, operationDesc, refundTime);
            return JsonResult(new { success = res.Item1, message = res.Item2 });
        }
        /// <summary>
        /// 审核退款
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AuditRefund(long mallId, long refundId, int status, string operationDesc)
        {
            if (!CheckMallPermission(mallId))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            var res = await RefundOrderBusiness.AuditRefund(mallId, refundId, status, Identity.CMSUser.ID, Identity.CMSUser.Name, operationDesc);
            return JsonResult(new { success = res.Item1, message = res.Item2 });
        }

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="refundIds"></param>
        /// <param name="status"></param>
        /// <param name="operationDesc"></param>
        /// <returns></returns>
        public ActionResult BatchAuditRefund(long mallId, List<long> refundIds, int status, string operationDesc) {
            if (!CheckMallPermission(mallId))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            var res =  RefundOrderBusiness.BatchAuditRefund(mallId, refundIds, status, Identity.CMSUser.ID, Identity.CMSUser.Name, operationDesc);
            return JsonResult(new { success = res.Item1, message = res.Item2 });
        }
        #endregion

        #region 订单操作日志
        /// <summary>
        /// 操作日志
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        public async Task<ActionResult> LogView(long rid)
        {
            var logList = await RefundOrderBusiness.GetLogListByOID(rid);
            return View(logList);
        }
        #endregion

        #region 订单项
        /// <summary>
        /// 获取退单项
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="refundId"></param>
        /// <returns></returns>
        public async Task<ActionResult> OrderItemView(long mallId, long refundId,long? refundItemId) {
            var result=await RefundOrderBusiness.getGiftOrderItemList(mallId, refundId);
            ViewBag.OrderItemList = result;
            if (result!=null&& result.Count>0) 
            {
                result = result.OrderBy(x => x.ID).ToList();
                if (refundItemId == null)
                {
                    refundItemId = result.FirstOrDefault().ID;
                }
                var orderItem = result.Where(x => x.ID == refundItemId).FirstOrDefault();
                ViewBag.Coupons = orderItem?.CouponList;
                ViewBag.CurrentOrderItemID = refundItemId;
            }
            ViewBag.RefundId = refundId;
            return View();
        }
        #endregion

        #region 导出

        private static string UploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="GID"></param>
        /// <param name="keyword"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> RecordExport(RefundOrderSearchModel request)
        {
            try
            {
                var isAdvanced = CommonBLL.IsMixedPayMall(request.mallId);
                if (request.endTime.HasValue)
                {
                    request.endTime = request.endTime.Value.AddDays(1);
                }
                if (request.refundEndTime.HasValue)
                {
                    request.refundEndTime = request.refundEndTime.Value.AddDays(1);
                }
                var orderlist = await RefundOrderBusiness.GetRefundOrderListNoPage(request.mallId, request.startTime, request.endTime, request.keyWord, request.refundStartTime, request.refundEndTime, request.refundNo, request.orderNo, request.mobile, request.giftPayType, request.status);
                if (orderlist==null|| orderlist.Count <= 0)
                {
                    return JsonResult(new
                    {
                        success = false,
                        message = "没有可以导出的数据"
                    });
                }
                var getExport = await Mc.Mall.Client.APIClient.GetInstance.GetExcel(new Mall.Service.ContractModel.Export.GetExportExcelRequest()
                {
                    ExportExcelType = 20052,
                });
                long downloadID = 0;
                if (getExport.Code == 1 && getExport.Data != null)
                {
                    downloadID = getExport.Data.ID;
                }
                else
                {
                    Mall.Service.ContractModel.Export.AddExportExcelRequest addExportExcelRequest = new Mall.Service.ContractModel.Export.AddExportExcelRequest()
                    {
                        MallID = request.mallId,
                        UserID = Identity.CMSUser.ID,
                        ExportExcelType = 20052,
                        FilterExp = Newtonsoft.Json.JsonConvert.SerializeObject(request)
                    };
                    // 下载中心添加一条记录
                    var result = await Mc.Mall.Client.APIClient.GetInstance.AddExcel(addExportExcelRequest);
                    if (result.Code != 1)
                    {
                        return JsonResult(new
                        {
                            success = false,
                            message = result.Message
                        });
                    }
                    downloadID = result.Data;
                }
                new Task(async () =>
                {
                    try
                    {
                        var memoryStream = ExcelUtil.ExportExcel(GetGiftRefundOrderDataTable(ReplaceWithSpecialChars(orderlist,2)));

                        var filename = string.Format("积分换礼退单记录_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmssfff"), request.mallId);
                        var basePath = Server.MapPath("~/Temp/giftorders/");
                        if (!Directory.Exists(basePath))
                        {
                            Directory.CreateDirectory(basePath);
                        }
                        var path = basePath + "//" + filename;
                        using (MemoryStream stream = new MemoryStream(memoryStream.ToArray()))
                        {
                            using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                            {
                                stream.WriteTo(fileStream);
                            }
                        }
                        var Upload = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
                        if (!string.IsNullOrWhiteSpace(Upload.Item1))
                        {
                            await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                            {
                                ID = downloadID,
                                Url = "",
                                Status = Mall.Enum.ExportExcelStatus.Failure,
                                Desc = $"上传表格失败：{Upload.Item1}"
                            });
                            Directory.Delete(basePath, true);  //删除临时文件
                            return;
                        }
                        Directory.Delete(basePath, true);  //删除临时文件
                        var url = Upload.Item2 + "?alias=" + HttpUtility.UrlEncode(filename);
                        await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                        {
                            ID = downloadID,
                            Url = url,
                            Status = Mall.Enum.ExportExcelStatus.ExportSuccess,
                            Desc = ""
                        });
                    }
                    catch (Exception ex)
                    {

                        await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                        {
                            ID = downloadID,
                            Url = "",
                            Status = Mall.Enum.ExportExcelStatus.Failure,
                            Desc = $"处理表格错误：{ex.Message}"
                        });
                    }

                }).Start();
                return JsonResult(new
                {
                    success = true,
                    message = "已成功加入下载列表"
                });
            }
            catch (Exception ex)
            {
                return JsonResult(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// 生成表单
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private static DataTable GetGiftRefundOrderDataTable(List<GiftRefundOrder> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单单号", typeof(string));
            dt.Columns.Add("退款单号", typeof(string));
            dt.Columns.Add("礼品编号", typeof(string));
            dt.Columns.Add("礼品分类", typeof(string));
            dt.Columns.Add("礼品名称", typeof(string));
            dt.Columns.Add("用户名", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("申请时间", typeof(string));
            dt.Columns.Add("退款数量", typeof(string));
            dt.Columns.Add("退款金额(元)", typeof(string));
            dt.Columns.Add("退还积分", typeof(string));
            dt.Columns.Add("退款时间", typeof(string));
            dt.Columns.Add("支付渠道", typeof(string));
            dt.Columns.Add("退款原因", typeof(string));
            dt.Columns.Add("退款方式", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            if (list != null)
            {
                foreach (var order in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单单号"] = order.OrderNo;
                    dr["退款单号"] = order.RefundNo;
                    dr["礼品编号"] = order.GiftID;
                    dr["礼品分类"] = order.GiftCategoryName;
                    dr["礼品名称"] = order.GiftName;
                    dr["用户名"] = order.UserName;
                    dr["手机号"] = order.Mobile;
                    dr["申请时间"] = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["退款数量"] = order.Count;
                    dr["退款金额(元)"] = order.RefundAmount;
                    dr["退还积分"] = order.RefundBonus;
                    dr["退款时间"] = order.ReturnBonusStatus != ReturnStatus.Returned || order.RefundTime == null ? "--" : order.RefundTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["支付渠道"] = order.PayType == 0 || order.PayType == null ? "--" : order.PayType.GetDesc();
                    dr["退款原因"] = order.RefundReason;
                    dr["退款方式"] = @order.RefundOrderType.GetDesc();
                    dr["状态"] = order.Status.GetDesc();
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        #endregion

        /// <summary>
        /// 隐私字段
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public List<GiftRefundOrder> ReplaceWithSpecialChars(List<GiftRefundOrder> orders, int? type = 1)
        {
            foreach (var item in orders)
            {
                item.Mobile = ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.UserName = ReplaceWithSpecialChars(item.UserName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
            }
            return orders;
        }
    }
}