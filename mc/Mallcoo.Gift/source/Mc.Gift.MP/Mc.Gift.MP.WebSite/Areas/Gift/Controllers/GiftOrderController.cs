using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Mc.Gift.MP.Business;
using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Gift.Entity;
using Mc.Mall.Code;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.CardVoucher.Enum;
using System.Net.Http;
using System.Data;
using System.IO;
using Mc.Gift.MP.WebSite.Areas.Gift.Models;
using MongoDB.Bson;
using System.Configuration;
using Mc.ClientUser.Service.ContractModel;
using Mc.Park.Enum.QualificationDiscount;
using Newtonsoft.Json;
using MongoDB.Driver;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    public class GiftOrderController : BaseController
    {
        #region 获取礼品订单列表
        /// <summary>
        /// 获取礼品订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<ActionResult> List(long mallID, long? GID, string mobile = "")
        {
            ViewBag.mallID = mallID;
            ViewBag.GID = GID;
            ViewBag.Mobile = mobile;
            // 查询快递公司
            ViewBag.ExpressList = await GiftOrderBussiness.GetExpressCompanys("");
            ViewBag.GiftCategoryList = await GiftCategoryBusiness.GetGiftCategoryListByMallID(mallID);

            return View();
        }



        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<PartialViewResult> ListView(OrderSearchModel search)
        {
            if(search.EndTime.HasValue)
            {
                search.EndTime = search.EndTime.Value.AddDays(1);
            }
            var orderlist = await GiftOrderBussiness.GetGiftOrderList(search.mallID, search.GID, search.StartTime, search.EndTime, search.keyword, search.orderStatus, search.sendCouponStatus, search.reduceFeeStatus,
                search.giftType, search.sortBy, search.sortDirection, search.pageIndex, search. pageSize, payType: search.payType, GiftCategoryID: search.GiftCategoryID, IsMPGift: search.IsMPGift);
            ViewBag.pager = new Pager().GetJumperForAjax(search.pageIndex, search.pageSize, (int)orderlist.Item1, search.jsFunc + "({0})");
            ViewBag.MallID = search.mallID;
            ViewBag.SortBy = search.sortBy;
            ViewBag.sortDirection = search.sortDirection;
            return PartialView("OrderListView", ReplaceWithSpecialChars(orderlist.Item2));
        }
        #endregion

        #region 订单导出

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
        [CheckPermission(PermissionList.GiftExchangeRecordList)]
        public async Task<JsonResult> RecordExport(OrderSearchModel search)
        {
            try
            {
                if (search.EndTime.HasValue)
                {
                    search.EndTime = search.EndTime.Value.AddDays(1);
                }
                var isAdvanced = CommonBLL.IsMixedPayMall(search.mallID);
                var listRes =await GiftOrderBussiness.GetGiftOrderListNoPage(search.mallID, search.GID, search.StartTime, search.EndTime, search.keyword, search.orderStatus, search.sendCouponStatus, search.reduceFeeStatus, search.giftType, payType: search.payType, GiftCategoryID: search.GiftCategoryID, IsMPGift: search.IsMPGift);
                if (listRes.Item1 == 0)
                {
                    return JsonResult(new
                    {
                        success =false,
                        message = "没有可以导出的数据"
                    });
                }
                var getExport = await Mc.Mall.Client.APIClient.GetInstance.GetExcel(new Mall.Service.ContractModel.Export.GetExportExcelRequest()
                {
                    ExportExcelType = Mall.Enum.ExportExcelType.GiftOrder.GetValue(),
                });
                long downloadID = 0;
                if (getExport.Code == 1 && getExport.Data != null)
                {
                    downloadID = getExport.Data.ID;
                }
                else
                {
                    Mall.Service.ContractModel.Export.AddExportExcelRequest request = new Mall.Service.ContractModel.Export.AddExportExcelRequest()
                    {
                        MallID = search.mallID,
                        UserID = Identity.CMSUser.ID,
                        ExportExcelType = Mall.Enum.ExportExcelType.GiftOrder.GetValue(),
                        FilterExp = search.ToJson()
                    };
                    // 下载中心添加一条记录
                    var result = await Mc.Mall.Client.APIClient.GetInstance.AddExcel(request);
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
                        var memoryStream = ExcelUtil.ExportExcel(GetGiftOrderDataTable(ReplaceWithSpecialChars(listRes.Item2,2), isAdvanced));

                        var filename = string.Format("积分换礼兑换记录_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmssfff"), search.mallID);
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
        private static DataTable GetGiftOrderDataTable(List<GiftOrder> list,bool isAdvanced)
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
                    dr["姓名(昵称)"] =order.UserName;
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
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        #region 获取礼品兑换记录下载列表
        /// <summary>
        /// 获取礼品兑换记录下载列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID">下载ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RecordDownLoadList)]
        public ActionResult DownLoadList(long mallID, string bussinessName = "GiftOrderExport")
        {
            ViewBag.Desc = "";
            var result = Mc.Park.OrderExportService.Thrift.Rpc.OrderExportServiceProxy.ExportTaskList(mallID, bussinessName, -1, pageSize: 20);
            if (result.Code == 0)
            {
                var taskListArray = Newtonsoft.Json.Linq.JArray.Parse(result.Result);

                return View(taskListArray);
            }
            return View();
        }
        #endregion

        #endregion

        #region 订单操作日志
        /// <summary>
        /// 操作日志
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        public async Task<ActionResult> LogView(long rid)
        {
            var logList = await GiftOrderLogBusiness.GetLogListByOID(rid);
            var order = await GiftOrderBussiness.GetGiftOrder(rid);
            ViewBag.IsMpBackground = (order.ExchangeSource==ExchangeSource.MpBackground&&order.OperatorId!=null);
            return View(logList);
        }
        #endregion

        #region 修改订单(超时处理,已退积分，已发券，补发券)
        /// <summary>
        /// 订单信息更新
        /// </summary>
        /// <param name="oid">订单ID</param>
        /// <param name="optype">类型：
        /// 1、扣积分超时
        /// 2、发券超时
        /// 3、标记为已退积分
        /// 4、补发券
        /// 5、扣权益超时
        /// </param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateGiftOrder(long oid, int optype, int opval = 0)
        {
            var order = await GiftOrderBussiness.GetGiftOrder(oid);
            if (!CheckMallPermission(order.MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            if (order == null)
            {
                return JsonResult(new { success = false, message = "当前操作的礼品订单不存在!" });
            }
            if (order.Status == OrderStatus.Success&&order.SendCouponStatus== SendCouponStatus.SentCoupon)
            {
                return JsonResult(new { success = false, message = "当前操作的礼品订单已发券!" });
            }
            // 订单log
            var log = new GiftOrderLog
            {
                MallID = order.MallID,
                GiftID = order.GiftID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                UID = Identity.CMSUser.ID,
                UserName = Identity.CMSUser.Name,
                CreateTime = DateTime.Now,
            };

            if (optype == 1)
            {
                order.ReduceFeeStatus = (opval == 0 ? ReduceFeeStatus.UnReduce : ReduceFeeStatus.Returned);
                log.Status = (opval == 0 ? GiftOrderLogStatus.ReduceFail : GiftOrderLogStatus.ReturnFeeSuccess);
                log.OperationDesc = $"CMS后台-订单扣积分状态从“超时”修改成“{order.ReduceFeeStatus.GetDesc()}”";
            }
            else if (optype == 2)
            {
                if (opval == 0)//已发券
                {
                    log.Status = GiftOrderLogStatus.SendCouponSuccess;
                    log.OperationDesc = $"CMS后台-发券状态从“{order.SendCouponStatus.GetDesc()}”修改成“已发券”";
                    order.SendCouponStatus = SendCouponStatus.SentCoupon;
                    order.Status = OrderStatus.Success;
                }
                else
                {

                    log.Status = GiftOrderLogStatus.SendCouponFail;
                    log.OperationDesc = $"CMS后台-扣积分状态为“已退还”,释放礼品库存{order.RealCount}";
                    order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                    order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                    order.Status = OrderStatus.Failed;
                    await DiscounRreturn(order);
                    // 已扣积分未发券，此处还原库存，还原限购信息
                    await GiftOrderBussiness.UpdateStockAndStatics(order);
                }
            }
            else if (optype == 3)
            {
                order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                order.Status = OrderStatus.Failed;

                log.Status = GiftOrderLogStatus.SendCouponFail;
                log.OperationDesc = $"CMS后台-订单由“已扣积分未发券”修改为“已退还积分”";
            }
            else
            {
                // 补发券
                await ReissuedCoupon(order, log);
                if(order.SendCouponStatus == SendCouponStatus.UnSendCoupon)// 发券失败
                {
                    // 添加日志
                    await GiftOrderLogBusiness.InsertAsync(log);
                    // 更新Order
                    order = await GiftOrderBussiness.UpdateOrderStatus(order);
                    return JsonResult(new { success = false, message = log.OperationDesc });
                }
            }
            // 添加日志
            await GiftOrderLogBusiness.InsertAsync(log);
            // 更新Order
            order = await GiftOrderBussiness.UpdateOrderStatus(order);
            if (order == null)
            {
                return JsonResult(new { success = false, message = "操作失败,请重试!" });
            }

            return JsonResult(new { success = true });

        }

        /// <summary>
        /// 退还机会
        /// </summary>
        /// <param name="order"></param>
        /// <param name="gift"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task DiscounRreturn(GiftOrder order)
        {
            // 订单log
            var log = new GiftOrderLog
            {
                MallID = order.MallID,
                GiftID = order.GiftID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                UID = Identity.CMSUser.ID,
                UserName = Identity.CMSUser.Name,
                CreateTime = DateTime.Now,
            };
            if (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Deducted && order.DiscountCoreDeduct != null) //没有发券且扣除成功，则退还次数
            {
                try
                {
                    var DiscountRollBackRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountRollBack(new Park.DiscountService.ContractModel.DiscountCore.RollbackRequest()
                    {
                        BusinessID = order.GiftID.ToString(),
                        MallID = order.MallID,
                        BusiType = BusiType.ExchangeGift,
                        SceneID = SceneType.PointExchange,
                        SerialNo = order.DiscountCoreDeduct.SerialNo,
                        UID = order.UID,
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        RightsID=order.DiscountCoreDeduct.RightsID
                     
                    });
                    log.ThirdLog =JsonConvert.SerializeObject(DiscountRollBackRes);
                    log.OperationDesc = $"CMS后台-扣积分状态为“已退还”,退还参与机会";
                    if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                    {
                       
                        if (!DiscountRollBackRes.Data.IsSuc)
                        {
                            log.Status = GiftOrderLogStatus.SendCouponFail;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                            log.OperationDesc += "失败-" + DiscountRollBackRes.Data.Msg;
                        }
                        else
                        {
                            log.OperationDesc += "成功";
                            order.DiscountCoreDeduct.OrderRecord = DiscountRollBackRes.Data.OrderRecord;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Return;
                        }
                    }
                    else
                    {
                        log.Status = GiftOrderLogStatus.DiscountCoreReturnFail;
                        order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.DeductFail;
                        log.OperationDesc += "失败-" + DiscountRollBackRes.Message;
                    }

                }
                catch (Exception ex)
                {
                    log.Status = GiftOrderLogStatus.DiscountCoreReturnTimeout;
                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                    log.OperationDesc += "失败-" + ex.Message;
                }
                // 添加日志
                await GiftOrderLogBusiness.InsertAsync(log);
                //var updator = Builders<GiftOrder>.Update
                // .Set(e => e.UpdateTime, DateTime.Now)
                // .Set(x => x.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus).Set(x => x.DiscountCoreDeduct, order.DiscountCoreDeduct);
                await GiftOrderBussiness.UpdateDiscountCoreDeductStatus(order);
            }

        }
        private async Task ReissuedCoupon(GiftOrder order, GiftOrderLog log)
        {
            var gift = await GiftInfoBusiness.GetGiftInfoDetail(order.GiftID);
            var userCouponList = new List<SendCoupon_UserInfo>();
            #region 处理数据
            if (gift.VoucherCoupon != null)
            {
                gift.VoucherCoupons = new List<MutiVoucherCoupon> {
                       new MutiVoucherCoupon {
                           BeginTime = gift.VoucherCoupon.BeginTime,
                           CardVoucherRealID = gift.CardVoucherRealID,
                           Count = 1,
                           EndTime = gift.VoucherCoupon.EndTime,
                           ID = gift.VoucherCoupon.ID,
                           IsPwdForVerify = gift.VoucherCoupon.IsPwdForVerify,
                           JoinShopStr = gift.VoucherCoupon.JoinShopStr,
                           LockCount = gift.StockCount,
                           Name  = gift.VoucherCoupon.Name,
                           RuleNo = gift.VoucherCoupon.RuleNo,
                           StatuName =gift.VoucherCoupon.StatuName,
                           StoreCount = gift.VoucherCoupon.StoreCount,
                           StoreOverCount = gift.VoucherCoupon.StoreOverCount,
                           TypeName = gift.VoucherCoupon.TypeName,
                           Verification = gift.VoucherCoupon.Verification,
                           YXQ = gift.VoucherCoupon.YXQ,
                           PlatformType =  CouponPlatformType.MallcooCoupon
                       }
                    };
            }
            foreach (var coupon in gift.VoucherCoupons)
            {
                for (int i = 0; i < (order.RealCount * coupon.Count); i++)
                {
                    userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                    {
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        PICMID = long.Parse(coupon.CardVoucherRealID),
                        UserID = order.UID,
                        UserName = order.UserName,
                        TraceID = $"{order.ID}-n-{coupon.ID}-{i}",
                        BussinessID = order.OrderNo,
                    });
                }
            }
            #endregion
            try
            {
                var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = order.MallID,
                    ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                    IsAllSuccess = true,
                    ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Other,
                    UserList = userCouponList
                });

                if (couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    order.SendCouponStatus = SendCouponStatus.SentCoupon;
                    order.Status = OrderStatus.Success;
                    order.CouponSendList = gift.VoucherCoupons.Select(e => new CouponSend
                    {
                        ID = e.ID,
                        Count = e.Count * order.RealCount,
                        CardVoucherRealID = e.CardVoucherRealID,
                        Name = e.Name,
                        RuleNo = e.RuleNo,
                        TypeName = e.TypeName
                    }).ToList();
                    order.CouponList = new List<CouponItem>();
                    foreach (var bCoupon in couponResult.Data)
                    {
                        if (bCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success|| bCoupon.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                        {
                            order.CouponList.Add(new CouponItem
                            {
                                CouponID = bCoupon.CVIID,
                                ExpiredTime = bCoupon.OverdueTime,
                                MallCooVCode = bCoupon.VCode
                            });
                        }
                    }
                    // log
                    var bf = couponResult.Data.Count(e => e.Code == Coupon.API.ClientCode.APIClientCode.Success);
                    var yf = couponResult.Data.Count(e => e.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive);
                    if (bf > 0)
                    {
                        log.CreateTime = DateTime.Now;
                        log.Status = GiftOrderLogStatus.ReSendCouponSuccess;
                        log.OperationDesc = $"CMS后台-调用补发券服务发券成功,补发券";
                        log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult.Data);
                    }

                    if (yf > 0)
                    {
                        log.CreateTime = DateTime.Now;
                        log.Status = GiftOrderLogStatus.SendCouponSuccess;
                        log.OperationDesc = $"CMS后台-调用补发券服务发券成功,已发券";
                        log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult.Data);
                    }

                    if (bf == 0 && yf == 0)
                    {
                        order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                        order.Status = OrderStatus.Exchanging;

                        log.CreateTime = DateTime.Now;
                        log.Status = GiftOrderLogStatus.ReSendCouponFail;
                        log.OperationDesc = $"CMS后台-调用补发券服务发券失败,{couponResult.Message}";
                        log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult.Data);
                    }
                }
                else
                {
                    order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                    order.Status = OrderStatus.Exchanging;

                    log.CreateTime = DateTime.Now;
                    log.Status = GiftOrderLogStatus.ReSendCouponFail;
                    log.OperationDesc = $"CMS后台-调用补发券服务发券失败,{couponResult.Message}";
                    log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult);
                }
            }
            catch (Exception ex)
            {
                order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                order.Status = OrderStatus.Failed;

                log.CreateTime = DateTime.Now;
                log.Status = GiftOrderLogStatus.ReSendCouponFail;
                log.OperationDesc = $"CMS后台-调用补发券服务异常";
                log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
            }
        }
        #endregion

        #region 获取口碑礼品订单列表
        /// <summary>
        /// 获取礼品订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftKouBeiOrderList)]
        public ActionResult KouBeiList(long mallID, long? GID)
        {
            ViewBag.mallID = mallID;
            ViewBag.GID = GID;
            return View();
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftKouBeiOrderList)]
        public async Task<PartialViewResult> KouBeiListView(long mallID, long? GID, string keyword, DateTime? StartTime, DateTime? EndTime, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, OrderStatus? orderStatus, GiftType? giftType, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            if (EndTime.HasValue)
            {
                EndTime = EndTime.Value.AddDays(1);
            }
            var orderlist = await GiftOrderBussiness.GetGiftOrderList(mallID, GID, StartTime, EndTime, keyword, orderStatus, sendCouponStatus, reduceFeeStatus, giftType, sortBy, sortDirection, pageIndex, pageSize,CouponType.KouBeiCoupon);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)orderlist.Item1, jsFunc + "({0})");
            ViewBag.MallID = mallID;
            ViewBag.SortBy = sortBy;
            ViewBag.sortDirection = sortDirection;
            return PartialView("OrderListView", orderlist.Item2);
        }
        #endregion

        #region 确认发货
        /// <summary>
        /// 确认发货
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="expressCode"></param>
        /// <param name="expressName"></param>
        /// <param name="trackingNumber"></param>
        /// <returns></returns>
        public async Task<JsonResult> ConfirmSend(long oid,string expressCode,string expressName,string trackingNumber)
        {
            var order = await GiftOrderBussiness.GetGiftOrder(oid);
            if (!CheckMallPermission(order.MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            if (order == null)
            {
                return JsonResult(new { success = false, message = "无效订单!" });
            }
            if (order.ExpressType != ExpressType.Express)
            {
                return JsonResult(new { success = false, message = "该订单为'自提'方式不支持快递!" });
            }
            // 更新发货状态
            order.ShipStatus = ShipStatus.Shipped;
            order.ExpressCompany = expressName;
            order.TrackingNumber = trackingNumber;
            order.ExpressCode = expressCode;
            order.ExpressTime = DateTime.Now;
            var flag = await GiftOrderBussiness.UpdateExpressInfo(order);
            // 记录日志
            var orderLog = new GiftOrderLog
            {
                CreateTime = DateTime.Now,
                GiftID = order.GiftID,
                MallID = order.MallID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                Status = GiftOrderLogStatus.SendOut,
                UID = order.UID,
                UserName = order.UserName,
                OperationDesc = $"已发货,快递单号：{trackingNumber}({expressName})"
            };
            await GiftOrderBussiness.AddGiftOrderLog(orderLog);
            return JsonResult(new { success = flag, message = "" });
        }
        #endregion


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

        #region 编辑备注
        public async Task<JsonResult> UpdateRemarks(long oid, string remarks)
        {
            var order = await GiftOrderBussiness.GetGiftOrder(oid);
            if (order == null)
            {
                return JsonResult(new { success = false, message = "无效订单!" });
            }
            if (!CheckMallPermission(order.MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            // 订单log
            var log = new GiftOrderLog
            {
                MallID = order.MallID,
                GiftID = order.GiftID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                UID = Identity.CMSUser.ID,
                UserName = Identity.CMSUser.Name,
                CreateTime = DateTime.Now,
                Operator= Identity.CMSUser.Name,
                OperatorId=Identity.CMSUser.ID
            };
            var newOrder = await GiftOrderBussiness.UpdateRemarks(oid, remarks);
            if (newOrder != null)
            {
                log.Status = GiftOrderLogStatus.MpOperate;
                log.OperationDesc = $"CMS后台-订单备注由“{order.Remarks}”修改为“{newOrder.Remarks}”";
                // 添加日志
                await GiftOrderLogBusiness.InsertAsync(log);
                return JsonResult(new { success = true, message = "" });
            }
            else {
                return JsonResult(new { success = false, message = "操作失败，请刷新后重试" });
            }
        }  
        #endregion
    }
}