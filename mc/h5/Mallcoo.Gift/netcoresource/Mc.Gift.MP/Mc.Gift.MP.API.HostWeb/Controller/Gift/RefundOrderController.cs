using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.RefundOrder;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Web;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{

    [CheckPermission(PermissionList.RefundOrderList)]
    public class RefundOrderController : BaseController
    {
        RefundOrderService refundOrderService;
        IWebHostEnvironment hostingEnvironment;
        public RefundOrderController(RefundOrderService _refundOrderService, IWebHostEnvironment _hostingEnvironment)
        {
            refundOrderService = _refundOrderService;
            hostingEnvironment = _hostingEnvironment;
        }

        /// <summary>
        /// 获取退单列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BasePageResponse<GiftRefundOrderModel>> GetRefundOrderPageList(RefundOrderPageListRequest request)
        {
            var result = await refundOrderService.GetRefundOrderPageList(request);
            result.Data = ReplaceWithSpecialChars(result.Data);
            return result;
        }

        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<List<GiftRefundOrderLogModel>>> GetLogsByOrderId(BaseIDRequest request)
        {
            return await refundOrderService.GetLogsByOrderId(request);
        }

        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<List<GiftOrderItemModel>>> GetOrderItem(OrderItemRequest request)
        {
            return await refundOrderService.GetOrderItem(request);
        }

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
        [HttpPost]
        public async Task<BaseResponse> RefundRecordExport(RefundOrderPageListRequest request)
        {
            try
            {
                //var isAdvanced = CommonBLL.IsMixedPayMall(request.mallId);
                if (request.EndTime.HasValue)
                {
                    request.EndTime = request.EndTime.Value.AddDays(1);
                }
                if (request.RefundEndTime.HasValue)
                {
                    request.RefundEndTime = request.RefundEndTime.Value.AddDays(1);
                }
                var orderlist = await refundOrderService.GetRefundOrderListNoPage(request);
                if (orderlist == null || orderlist.Count <= 0)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "没有可以导出的数据"
                    };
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
                        MallID = request.MallID,
                        UserID = Identity.CMSUser.ID,
                        ExportExcelType = 20052,
                        FilterExp = Newtonsoft.Json.JsonConvert.SerializeObject(request)
                    };
                    // 下载中心添加一条记录
                    var result = await Mc.Mall.Client.APIClient.GetInstance.AddExcel(addExportExcelRequest);
                    if (result.Code != 1)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = result.Message
                        };
                    }
                    downloadID = result.Data;
                }
                new Task(async () =>
                {
                    try
                    {
                        var memoryStream = ExcelUtil.ExportExcel(GetGiftRefundOrderDataTable(ReplaceWithSpecialChars(orderlist,2)));

                        var filename = string.Format("积分换礼退单记录_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmssfff"), request.MallID);

                        var basePath = Path.Combine(hostingEnvironment.ContentRootPath, "Temp/giftorders/");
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
                        var Upload = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.UploadBasePath, "public", path);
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
                return new BaseResponse()
                {
                    Code = 1,
                    Message = "已成功加入下载列表"
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 生成表单
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private DataTable GetGiftRefundOrderDataTable(List<GiftRefundOrder> list)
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


        /// <summary>
        /// 手动处理
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse> UpdateRefundOrder(UpdateRefundOrderRequest request)
        {
            return await refundOrderService.UpdateRefundOrder(request);
        }
        /// <summary>
        /// 标记状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse> MarkStatus(MarkStatusRequest request)
        {
            return await refundOrderService.MarkStatus(request);
        }
        /// <summary>
        /// 退款审核
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse> AuditRefund(AuditRefundRequest request)
        {
            return await refundOrderService.AuditRefund(request);
        }
        /// <summary>
        /// 批量审核
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public BaseResponse BatchAuditRefund(BatchAuditRefundRequest request)
        {
            return  refundOrderService.BatchAuditRefund(request);
        }

        /// <summary>
        /// 隐私字段
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public List<GiftRefundOrderModel> ReplaceWithSpecialChars(List<GiftRefundOrderModel> orders, int? type = 1)
        {
            foreach (var item in orders)
            {
                item.Mobile = ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.UserName = ReplaceWithSpecialChars(item.UserName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
            }
            return orders;
        }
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
