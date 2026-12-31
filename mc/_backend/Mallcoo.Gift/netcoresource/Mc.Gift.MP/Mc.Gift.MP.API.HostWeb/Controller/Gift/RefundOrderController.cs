using Google.Protobuf.Collections;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Order;
using Mc.Gift.MP.ContractModel.Gift.Model.RefundOrder;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.ContractModel.PayCenter;
using Mc.Gift.MP.Service.Gift;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using System.Collections.Generic;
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
            //获取支付渠道信息列表
            var channelInfoList = await PayService.GetPayChannelSupportListAsync();
            result.Data = ReplaceWithSpecialChars(result.Data, channelInfoList);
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
                if (!request.EndTime.HasValue || !request.StartTime.HasValue)
                {
                    return new BasePageResponse<GiftRefundOrderModel>()
                    {
                        Code = 0,
                        Message = "申请时间必须选择"
                    };
                }
                if (request.EndTime.HasValue)
                {
                    request.EndTime = request.EndTime.Value.AddDays(1);
                }
                if (request.RefundEndTime.HasValue)
                {
                    request.RefundEndTime = request.RefundEndTime.Value.AddDays(1);
                }
                if (request.EndTime.Value > request.StartTime.Value.AddYears(1))
                {
                    return new BasePageResponse<GiftRefundOrderModel>()
                    {
                        Code = 0,
                        Message = "申请时间的开始时间和结束时间的时间差不能大于1年"
                    };
                }
                var listRes = await refundOrderService.GetExportMinIdAndMaxId(request);
                if (listRes.Item1 == 0)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "没有可以导出的数据"
                    };
                }


                //获取支付渠道信息列表
                var channelInfoList = await PayService.GetPayChannelSupportListAsync();
                //var getExport = await Mc.Mall.Client.APIClient.GetInstance.GetExcel(new Mall.Service.ContractModel.Export.GetExportExcelRequest()
                //{
                //    ExportExcelType = 20052,
                //});
                long downloadID = 0;
                //if (getExport.Code == 1 && getExport.Data != null)
                //{
                //    downloadID = getExport.Data.ID;
                //}
                //else
                //{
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
                //}
                _ = Task.Run(async () =>
                {

                    var filename = string.Format("积分换礼退单记录_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmssfff"), request.MallID);
                    // 推荐使用依赖注入获取环境路径，而不是Server.MapPath
                    var basePath = Path.Combine(hostingEnvironment.ContentRootPath, "Temp/giftorders/");
                    Directory.CreateDirectory(basePath);
                    var tempFile = Path.Combine(basePath, filename);
                    try
                    {
                        List<GiftRefundOrder> orders = new List<GiftRefundOrder>();
                        long maxId = listRes.Item2;
                        long minId = maxId - 1000;
                        do
                        {
                            minId = minId < listRes.Item1 ? listRes.Item1 - 1 : minId;//如果当前分页的最小值小于导出数据的最小值则使用导出数据的最小值减一作为最后一条id

                            //查询保持 大于最小值，小于等于最大值
                            var list = await refundOrderService.GetListByExport(request, minId, maxId);
                            if (list != null && list.Count > 0)
                            {
                                orders.AddRange(list);
                            }
                            maxId = minId;//查询完成后更新下一轮查询的最大值为本轮查询的最小值
                            minId = minId - 1000;//更新下一轮查询的最小值为本轮查询的最小值减1000
                        } while (maxId >= listRes.Item1);
                        MiniExcel.SaveAs(tempFile, GetExportInfo(orders, channelInfoList), sheetName: "退单记录", overwriteFile: true);
                        var Upload = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.UploadBasePath, "public", tempFile);
                        if (!string.IsNullOrWhiteSpace(Upload.Item1))
                        {
                            await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                            {
                                ID = downloadID,
                                Url = "",
                                Status = Mall.Enum.ExportExcelStatus.Failure,
                                Desc = $"上传表格失败：{Upload.Item1}"
                            });
                            return;
                        }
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
                    finally
                    {
                        if (System.IO.File.Exists(tempFile))
                            System.IO.File.Delete(tempFile);
                    }

                });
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
        private IEnumerable<RefundExportModel> GetExportInfo(List<GiftRefundOrder> orders, List<SupportPayChannelModel> channelList)
        {
            return orders.Select(o => new RefundExportModel
            {
                OrderNo = o.OrderNo,
                RefundNo = o.RefundNo,
                GiftID = o.GiftID.ToString(),
                GiftCategoryName = o.GiftCategoryName,
                GiftName = o.GiftName,
                UserName = o.UserName,
                Mobile = o.Mobile,
                ApplyTime = o.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Count = o.Count.ToString(),
                RefundAmount = o.RefundAmount.ToString("0.##"),
                RefundBonus = o.RefundBonus.ToString(),
                RefundTime = o.ReturnBonusStatus != ReturnStatus.Returned || o.RefundTime == null
                       ? "--"
                       : o.RefundTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                PayType = o.PayType == 0 || o.PayType == null
                       ? "--"
                       :PayService.GetPayChannelDesc(channelList, o.PayType.Value),
                RefundReason = o.RefundReason,
                RefundWay = o.RefundOrderType.GetDesc(),
                Status = o.Status.GetDesc()
            });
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
                   // dr["支付渠道"] = order.PayType == 0 || order.PayType == null ? "--" : order.PayType.GetDesc();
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
        private List<GiftRefundOrderModel> ReplaceWithSpecialChars(List<GiftRefundOrderModel> orders, List<SupportPayChannelModel> channelList, int? type = 1)
        {
            foreach (var item in orders)
            {
                item.Mobile = ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.UserName = ReplaceWithSpecialChars(item.UserName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
                item.PayTypeName = item.PayType == 0 || item.PayType == null
                       ? "--"
                       : PayService.GetPayChannelDesc(channelList, item.PayType.Value);
            }
            return orders;
        }
        ///// <summary>
        ///// 隐私字段
        ///// </summary>
        ///// <param name="orders"></param>
        ///// <returns></returns>
        //private List<GiftRefundOrder> ReplaceWithSpecialChars(List<GiftRefundOrder> orders, int? type = 1)
        //{
        //    foreach (var item in orders)
        //    {
        //        item.Mobile = ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
        //        item.UserName = ReplaceWithSpecialChars(item.UserName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
        //    }
        //    return orders;
        //}
    }
}
