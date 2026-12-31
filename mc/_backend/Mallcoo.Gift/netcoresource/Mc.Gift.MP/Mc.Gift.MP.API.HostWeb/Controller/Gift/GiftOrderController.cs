using Mc.Gift.Entity;
using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Order;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using NPOI.SS.Formula.Functions;
using System.Collections.Generic;
using System.Data;
using System.Web;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    public class GiftOrderController : BaseController
    {

        GiftOrderService giftOrderService;
        IWebHostEnvironment hostingEnvironment;


        public GiftOrderController(GiftOrderService _giftOrderService, IWebHostEnvironment _hostingEnvironment)
        {
            giftOrderService = _giftOrderService;
            hostingEnvironment = _hostingEnvironment;
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<BasePageResponse<GiftOrderModel>> GetOrderPageList(OrderPageListRequest request)
        {
            var result = await giftOrderService.GetOrderPageList(request);
            result.Data = ReplaceWithSpecialChars(result.Data);
            return result;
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
        //[CheckPermission(PermissionList.GiftExchangeRecordList)]
        [HttpPost]
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<BaseResponse> RecordExport(OrderPageListRequest request)
        {
            try
            {

                if (!request.EndTime.HasValue || !request.StartTime.HasValue)
                {
                    return new BasePageResponse<GiftOrderModel>()
                    {
                        Code = 0,
                        Message = "兑换日期必须选择"
                    };
                }
                if (request.EndTime.HasValue)
                {
                    request.EndTime = request.EndTime.Value.AddDays(1);
                }
                if (request.EndTime.Value > request.StartTime.Value.AddYears(1))
                {
                    return new BasePageResponse<GiftOrderModel>()
                    {
                        Code = 0,
                        Message = "兑换日期的开始时间和结束时间的时间差不能大于1年"
                    };
                }
                //var isAdvanced = CommonBLL.IsMixedPayMall(search.mallID);
                var listRes = await giftOrderService.GetExportMinIdAndMaxId(request);
                if (listRes.Item1 == 0)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "没有可以导出的数据"
                    };
                }
                //var getExport = await Mc.Mall.Client.APIClient.GetInstance.GetExcel(new Mall.Service.ContractModel.Export.GetExportExcelRequest()
                //{
                //    ExportExcelType = Mall.Enum.ExportExcelType.GiftOrder.GetValue(),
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
                    ExportExcelType = Mall.Enum.ExportExcelType.GiftOrder.GetValue(),
                    FilterExp = request.MallID+request.StartTime.Value.ToString("yyyyMMddHHmmssfff") + request.EndTime.Value.ToString("yyyyMMddHHmmssfff")+(request.GID?.ToString()??"")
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
                    var filename = string.Format("积分换礼兑换记录_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmssfff"), request.MallID);
                    // 推荐使用依赖注入获取环境路径，而不是Server.MapPath
                    var basePath = Path.Combine(hostingEnvironment.ContentRootPath, "Temp/giftorders/");
                    Directory.CreateDirectory(basePath);
                    var tempFile = Path.Combine(basePath, filename);
                    try
                    {
                        List<GiftOrder> orders = new List<GiftOrder>();
                        long maxId = listRes.Item2;
                        long minId = maxId - 1000;
                        do
                        {
                            minId = minId < listRes.Item1 ? listRes.Item1 - 1 : minId;//如果当前分页的最小值小于导出数据的最小值则使用导出数据的最小值减一作为最后一条id

                            //查询保持 大于最小值，小于等于最大值
                            var list = await giftOrderService.GetListByExport(request, minId, maxId);
                            if (list != null && list.Count > 0)
                            {
                                orders.AddRange(list);
                            }
                            maxId = minId;//查询完成后更新下一轮查询的最大值为本轮查询的最小值
                            minId = minId - 1000;//更新下一轮查询的最小值为本轮查询的最小值减1000
                        } while (maxId >= listRes.Item1);
                        MiniExcel.SaveAs(tempFile, GetExportInfo(orders, true), sheetName: "兑换记录", overwriteFile: true);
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
        private object GetExportInfo(List<GiftOrder> orders, bool isAdvanced)
        {
            if (isAdvanced)
            {
                return orders.Select(s => new OrderExportModel
                {
                    OrderNo = s.OrderNo,
                    GiftName = s.GiftName,
                    GiftID = s.GiftID.ToString(),
                    GiftType = s.GiftType.GetDesc(),
                    GiftCategoryName = s.GiftCategoryName,
                    GiftNo = s.GiftNo,
                    UserName = s.UserName,
                    Mobile = s.Mobile,
                    CardNo = s.CardNo,
                    RealCount = s.RealCount.ToString(),
                    CreateTime = s.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    GiftPayType = s.GiftPayType.GetDesc(),
                    RealFee = s.RealFee.ToString(),
                    PayMoney = s.PayMoney.ToString("0.##"),
                    PayStatus = s.PayStatus.GetDesc(),
                    ReduceFeeStatus = s.ReduceFeeStatus.GetDesc(),
                    SendCouponStatus = s.SendCouponStatus.GetDesc(),
                    Status = s.Status.GetDesc(),
                    IsMPGift = !s.IsMPGift.HasValue ? "--" : s.IsMPGift.Value ? "是" : "否",
                    ExpressType = s.ExpressType.GetDesc(),
                    ShipStatus = s.ShipStatus.GetDesc(),
                    ShippingName = s.ShippingName,
                    ShippingMobile = s.ShippingMobile,
                    ProvincialAreas = s.ProvincialAreas,
                    ShippingAddress = s.ShippingAddress,
                    ExpressCompany = s.ExpressCompany,
                    TrackingNumber = s.TrackingNumber,
                    Remarks = s.Remarks,
                    IsHasRefund = s.IsHasRefund ? "是" : "否",
                    RefundCount = s.RefundCount > 0 ? s.RefundCount.ToString() : "--",
                    RefundBonus = s.RefundBonus > 0 ? s.RefundBonus.ToString() : "--",
                    RefundAmount = s.RefundAmount > 0 ? s.RefundAmount.ToString("0.##") : "--",
                    RefundDiscountMoney = s.RefundDiscountMoney > 0 ? s.RefundDiscountMoney.ToString("0.##")
                                    : (s.RefundCount > 0 ? s.DiscountMoney.ToString("0.##") : "--")
                });
            }
            else
            {
                return orders.Select(s => new OrderExportByNoAdvancedModel
                {
                    OrderNo = s.OrderNo,
                    GiftName = s.GiftName,
                    GiftID = s.GiftID.ToString(),
                    GiftType = s.GiftType.GetDesc(),
                    GiftCategoryName = s.GiftCategoryName,
                    GiftNo = s.GiftNo,
                    UserName = s.UserName,
                    Mobile = s.Mobile,
                    CardNo = s.CardNo,
                    RealCount = s.RealCount.ToString(),
                    CreateTime = s.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    GiftPayType = s.GiftPayType.GetDesc(),
                    RealFee = s.RealFee.ToString(),
                    PayMoney = s.PayMoney.ToString("0.##"),
                    PayStatus = s.PayStatus.GetDesc(),
                    ReduceFeeStatus = s.ReduceFeeStatus.GetDesc(),
                    SendCouponStatus = s.SendCouponStatus.GetDesc(),
                    Status = s.Status.GetDesc(),
                    IsMPGift = !s.IsMPGift.HasValue ? "--" : s.IsMPGift.Value ? "是" : "否",
                    Remarks = s.Remarks,
                    IsHasRefund = s.IsHasRefund ? "是" : "否",
                    RefundCount = s.RefundCount > 0 ? s.RefundCount.ToString() : "--",
                    RefundBonus = s.RefundBonus > 0 ? s.RefundBonus.ToString() : "--",
                    RefundAmount = s.RefundAmount > 0 ? s.RefundAmount.ToString("0.##") : "--",
                    RefundDiscountMoney = s.RefundDiscountMoney > 0 ? s.RefundDiscountMoney.ToString("0.##")
                                        : (s.RefundCount > 0 ? s.DiscountMoney.ToString("0.##") : "--")
                });
            }

        }
        /// <summary>
        /// 生成表单
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private DataTable GetGiftOrderDataTable(List<GiftOrder> list, bool isAdvanced)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("礼品名称", typeof(string));
            dt.Columns.Add("礼品编号", typeof(string));
            dt.Columns.Add("库存来源", typeof(string));
            dt.Columns.Add("礼品分类", typeof(string));
            dt.Columns.Add("第三方礼品编码", typeof(string));
            dt.Columns.Add("姓名(昵称)", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("兑换数量", typeof(string));
            dt.Columns.Add("兑换时间", typeof(string));
            dt.Columns.Add("支付方式", typeof(string));
            dt.Columns.Add("支付积分", typeof(string));
            dt.Columns.Add("应支付金额", typeof(string));
            dt.Columns.Add("支付状态", typeof(string));
            dt.Columns.Add("扣积分状态", typeof(string));
            dt.Columns.Add("发券状态", typeof(string));
            dt.Columns.Add("兑换状态", typeof(string));
            dt.Columns.Add("客服台礼品", typeof(string));
            if (isAdvanced)
            {
                dt.Columns.Add("物流方式", typeof(string));
                dt.Columns.Add("发货状态", typeof(string));
                dt.Columns.Add("收货人", typeof(string));
                dt.Columns.Add("收货人手机号", typeof(string));
                dt.Columns.Add("收货省市区", typeof(string));
                dt.Columns.Add("收货地址", typeof(string));
                dt.Columns.Add("快递公司", typeof(string));
                dt.Columns.Add("快递单号", typeof(string));
            }
            dt.Columns.Add("备注", typeof(string));
            dt.Columns.Add("是否有退款", typeof(string));
            dt.Columns.Add("退还数量", typeof(string));
            dt.Columns.Add("退还积分", typeof(string));
            dt.Columns.Add("退还金额", typeof(string));
            dt.Columns.Add("退还优惠", typeof(string));
            if (list != null)
            {
                foreach (var order in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单号"] = order.OrderNo;
                    dr["礼品名称"] = order.GiftName;
                    dr["礼品编号"] = order.GiftID;
                    dr["库存来源"] = order.GiftType.GetDesc();
                    dr["礼品分类"] = order.GiftCategoryName;
                    dr["第三方礼品编码"] = order.GiftNo;
                    dr["姓名(昵称)"] = order.UserName;
                    dr["手机号"] = order.Mobile;
                    dr["会员卡号"] = order.CardNo;
                    dr["兑换数量"] = order.RealCount;
                    dr["兑换时间"] = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["支付方式"] = order.GiftPayType.GetDesc();
                    dr["支付积分"] = order.RealFee;
                    dr["应支付金额"] = order.PayMoney;
                    dr["支付状态"] = order.PayStatus.GetDesc();
                    dr["扣积分状态"] = order.ReduceFeeStatus.GetDesc();
                    dr["发券状态"] = order.SendCouponStatus.GetDesc();
                    dr["兑换状态"] = order.Status.GetDesc();
                    dr["客服台礼品"] = !order.IsMPGift.HasValue ? "--" : order.IsMPGift.Value ? "是" : "否";
                    if (isAdvanced)
                    {
                        dr["物流方式"] = order.ExpressType.GetDesc();
                        dr["发货状态"] = order.ShipStatus.GetDesc(); ;
                        dr["收货人"] = order.ShippingName;
                        dr["收货人手机号"] = order.ShippingMobile;
                        dr["收货省市区"] = order.ProvincialAreas;
                        dr["收货地址"] = order.ShippingAddress;
                        dr["快递公司"] = order.ExpressCompany;
                        dr["快递单号"] = order.TrackingNumber;
                    }
                    dr["备注"] = order.Remarks;
                    dr["是否有退款"] = order.IsHasRefund ? "是" : "否";
                    dr["退还数量"] = order.RefundCount > 0 ? order.RefundCount.ToString() : "--";
                    dr["退还积分"] = order.RefundBonus > 0 ? order.RefundBonus.ToString() : "--";
                    dr["退还金额"] = order.RefundAmount > 0 ? order.RefundAmount.ToString("0.##") : "--";
                    dr["退还优惠"] = order.RefundDiscountMoney > 0 ? order.RefundDiscountMoney.ToString("0.##") : (order.RefundCount > 0 ? order.DiscountMoney.ToString("0.##") : "--");
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// 获取日志
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<BaseResponse<GiftOrderLogModel>> GetLogByOrderId(BaseIDRequest request)
        {
            return await giftOrderService.GetLogByOrderId(request);
        }


        /// <summary>
        /// 确认发货
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<BaseResponse> ConfirmSend(ConfirmSendRequest request)
        {
            return await giftOrderService.ConfirmSend(request);
        }

        /// <summary>
        /// 修改订单(超时处理,已退积分，已发券，补发券)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<BaseResponse> UpdateGiftOrder(UpdateGiftOrderRequest request)
        {
            return await giftOrderService.UpdateGiftOrder(request);
        }


        /// <summary>
        /// 隐私字段
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public List<GiftOrderModel> ReplaceWithSpecialChars(List<GiftOrderModel> orders, int? type = 1)
        {
            foreach (var item in orders)
            {
                item.Mobile = ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.UserName = ReplaceWithSpecialChars(item.UserName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
                item.ShippingName = ReplaceWithSpecialChars(item.ShippingName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
                item.ShippingMobile = ReplaceWithSpecialChars(item.ShippingMobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.ProvincialAreas = ReplaceWithSpecialChars(item.ProvincialAreas, 3, 0, isReplace: CheckDataPermission(DataPermissionList.HomeAddress, type));
                item.ShippingAddress = ReplaceWithSpecialChars(item.ShippingAddress, 0, 0, isReplace: CheckDataPermission(DataPermissionList.HomeAddress, type));
            }
            return orders;
        }
        /// <summary>
        /// 隐私字段
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public List<GiftOrder> ReplaceWithSpecialChars(List<GiftOrder> orders, int? type = 1)
        {
            foreach (var item in orders)
            {
                item.Mobile = ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.UserName = ReplaceWithSpecialChars(item.UserName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
                item.ShippingName = ReplaceWithSpecialChars(item.ShippingName, 1, 0, isReplace: CheckDataPermission(DataPermissionList.Name, type));
                item.ShippingMobile = ReplaceWithSpecialChars(item.ShippingMobile, 3, 4, isReplace: CheckDataPermission(DataPermissionList.Mobile, type));
                item.ProvincialAreas = ReplaceWithSpecialChars(item.ProvincialAreas, 3, 0, isReplace: CheckDataPermission(DataPermissionList.HomeAddress, type));
                item.ShippingAddress = ReplaceWithSpecialChars(item.ShippingAddress, 0, 0, isReplace: CheckDataPermission(DataPermissionList.HomeAddress, type));
            }
            return orders;
        }

        /// <summary>
        /// 更新备注
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<BaseResponse> UpdateRemarks(UpdateRemarksRequest request)
        {
            return await giftOrderService.updateRemarks(request);
        }
    }
}
