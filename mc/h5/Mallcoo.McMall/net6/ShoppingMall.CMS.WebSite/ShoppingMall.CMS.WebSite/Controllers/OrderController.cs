using Mall.Entity;
using Mallcoo.PMS.Client;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场订单
    /// </summary>
    public class OrderController : BaseController
    {
        /// <summary>
        /// 订单首页
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.OrderList, pclPermission: PermissionType.PCL_OrderList)]
        public ActionResult Index(long shopID = 0, string groupOrderNo = "")
        {
            var model = new OrderIndexModel();
            var result = CMSAPIClient._client.Get<Result<List<ExpressCompany>>>(CMSAPIUrlConfig.Express_Companys);

            model.ExpressCompanys = result.Data.Where(r => r.Status == Status.Normal).ToList();


            if (IsPCLUser)
            {
                var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);
                model.Malls = resultMalls.Data ?? new List<MallInfoModel>();

                //获取所有的渠道信息
                var url = string.Format(CMSAPIUrlConfig.PCL_GetChannels, 0);
                var rusultChannels = CMSAPIClient._client.Get<Result<ProductChannelDomain>>(url);

                model.ProductChannels = rusultChannels.Data?.ProductChannels ?? new List<ProductChannelModel>();
            }
            ViewBag.GroupOrderNo = groupOrderNo;
            ViewBag.MallID = MallID;
            return View(model);
        }

        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.OrderList, pclPermission: PermissionType.PCL_OrderList)]
        public IActionResult Orders(OrderSearch model)
        {
            return View();
        }

        /// <summary>
        /// 商户 订单列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderList)]
        public ActionResult OrdersForShop(OrderSearch model)
        {
            try
            {
                var viewModel = new OrdersModel();
                var result = CMSAPIClient._client.Post<OrderSearch, Result<OrderDomain>>(CMSAPIUrlConfig.Order_Search, model);
                ViewBag.IsPCL = 0;
                if (result.Code == CodeEnum.Success)
                {

                    viewModel.OrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.OrderCount, "Order.getOrderList({0})");
                    return View("Orders", viewModel);
                }
                else
                {
                    throw result.Exception ?? new Exception(result.Message);
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }



        /// <summary>
        /// 订单明细
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderDetail)]
        public ActionResult OrderDetail(long ID, long mallID = 0, long shopID = 0)
        {
            var api = string.Format(CMSAPIUrlConfig.Order_Get, ID, mallID, shopID);
            var result = CMSAPIClient._client.Get<Result<OrderRoot>>(api);
            if (result.Code == CodeEnum.Success)
            {
                return View(result.Data);
            }
            else
            {
                throw result.Exception ?? new Exception(result.Message);
            }
        }

        public JsonResult GetShops(long MallId)
        {
            var api = string.Format(CMSAPIUrlConfig.MallShop_GetShops, MallId);
            var result = CMSAPIClient._client.Get<Result<List<Shop>>>(api);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new { model = result.Data });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }

        /// <summary>
        /// 提货券首页
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.DeliveryCouponList)]
        public ActionResult DeliveryCoupon()
        {
            ViewBag.MallID = MallID;
            return View();
        }


        /// <summary>
        /// 提货券查询列表
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.DeliveryCouponList)]
        public ActionResult DeliveryCoupons(DeliveryCouponSearch model)
        {
            try
            {
                model.MallID = MallID;
                var result = CMSAPIClient._client.Post<DeliveryCouponSearch, Result<DeliveryCouponDomain>>(CMSAPIUrlConfig.DeliveryCoupon_Search, model);
                if (result.Code == CodeEnum.Success)
                {
                    var viewModel = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, Convert.ToInt32(result.Data.Count), "CouponVerify.getCouponList({0})");
                    return View(viewModel);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }

        }

        /// <summary>
        /// 单个提货券明细
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.DeliveryCouponDetail)]
        [HttpPost]
        public ActionResult DeliveryDetail(DeliveryCouponSearch search)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(search.SVCode))
                {
                    throw new Exception("请输入验证码");
                }
                search.MallID = MallID;
                search.ShopID = ShopID;
                var result = CMSAPIClient._client.Post<DeliveryCouponSearch, Result<DeliveryDetail>>(CMSAPIUrlConfig.DeliveryCoupon_Detail, search);
                if (result.Code == CodeEnum.Success)
                {
                    if (result.Data.DeliveryCoupon == null)
                    {
                        throw new Exception("提货券不存在");
                    }
                    if (result.Data.OrderRoot.Order == null)
                    {
                        throw new Exception("提货券对应的订单不存在");
                    }
                    return View(result.Data);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        ///  验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliveryCouponVerify)]
        public ActionResult Verify(DeliveryCouponVerify model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.SVCode))
                {
                    throw new Exception("请输入验证码");
                }
                model.MallID = MallID;
                var result = CMSAPIClient._client.Post<DeliveryCouponVerify, Result>(CMSAPIUrlConfig.DeliveryCoupon_Verify, model);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 订单快递
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderExpress)]
        public ActionResult OrderExpress(long orderID, long mallID, long shopID = 0, long returnOrderID = 0, long expressID = 0)
        {
            ViewBag.mallID = mallID;
            try
            {
                #region 获取所有的物流公司

                var expressCompanys = CMSAPIClient._client.Get<Result<List<ExpressCompany>>>(CMSAPIUrlConfig.Express_Companys);

                ViewBag.ExpressCompanys = expressCompanys.Data.Where(r => r.Status == Status.Normal).ToList();

                #endregion

                #region 获取订单信息
                var api = string.Format(CMSAPIUrlConfig.Order_Get, orderID, mallID, shopID);
                var orderResult = CMSAPIClient._client.Get<Result<OrderRoot>>(api);
                ViewBag.Order = null;
                if (orderResult.Code == CodeEnum.Success && orderResult.Data != null && orderResult.Data.Order != null)
                {
                    ViewBag.Order = orderResult.Data.Order;
                }
                #endregion

                #region 获取物流信息
                var data = new Dictionary<string, string>();
                data.Add("orderID", orderID.ToString());
                data.Add("mallID", mallID.ToString());
                data.Add("returnOrderID", returnOrderID.ToString());
                var result = CMSAPIClient._client.Get<Result<OrderExpress>>(CMSAPIUrlConfig.Order_OrderExpress, data);
                if (result.Code == CodeEnum.Success)
                {
                    var returnData = result.Data.OrderExpressModelList[0];//默认返回第一个
                    if (expressID != 0 && result.Data.OrderExpressModelList.Where(x => x.Express.ID == expressID).FirstOrDefault() != null)
                    {
                        returnData = result.Data.OrderExpressModelList.Where(x => x.Express.ID == expressID).FirstOrDefault();
                    }
                    ViewBag.OrderExpressModelList = result.Data.OrderExpressModelList;

                    ViewBag.IsPCL = IsPCLUser ? 1 : 0;

                    ViewBag.isReturnOrderExpress = returnOrderID > 0 ? true : false;

                    return View(returnData);
                }
                else
                {
                    throw result.Throw();
                }
                #endregion


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 订单快递  
        /// </summary>
        /// <param name="ecode">快递公司</param>
        /// <param name="enumber">快递单号</param>
        /// <param name="shopID">商铺ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderExpress)]
        public ActionResult OrderExpressOld(string ecode, string enumber, long shopID)
        {
            try
            {
                var data = new Dictionary<string, string>();
                data.Add("ecode", ecode);
                data.Add("enumber", enumber);
                var result = CMSAPIClient._client.Get<Result<OrderExpress>>(CMSAPIUrlConfig.Order_OrderExpressOld, data);
                if (result.Code == CodeEnum.Success)
                {
                    return View(result.Data);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 订单导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.OrderExport)]
        public async Task<JsonResult> Export(OrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderSearch, Result>(CMSAPIUrlConfig.Order_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 对账单导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.OrderExport)]
        public async Task<JsonResult> AccountStatementExport(OrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderSearch, Result>(CMSAPIUrlConfig.AccountStatement_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 提货券导出
        /// </summary>
        /// <param name="ShopID"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="Status"></param>
        /// <param name="OrderNo"></param>
        /// <param name="SVCode"></param>
        [CheckPermission(PermissionType.DeliveryCouponExport)]
        public async Task<Result> DeliveryCouponExport(DeliveryCouponSearch search)
        {
            try
            {
                search.MallID = MallID;
                var result = await CMSAPIClient._client.PostAsync<DeliveryCouponSearch, Result>(CMSAPIUrlConfig.DeliveryCoupon_Export, search);
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// 订单评论
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderComment)]
        public ActionResult OrderComment(long orderID)
        {
            try
            {
                var data = new Dictionary<string, string>();
                data.Add("orderID", orderID.ToString());
                data.Add("mallID", MallID.ToString());
                var result = CMSAPIClient._client.Get<Result<OrderComment>>(CMSAPIUrlConfig.Order_Comment, data);
                if (result.Code == CodeEnum.Success)
                {
                    return View(result.Data);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 发货
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public ActionResult Send(OrderSendModel model)
        {
            try
            {
                var post = new OrderUpdate()
                {
                    MallID = model.MallID,
                    OrderID = model.FaHuoOrderId,
                    OrderSend = new List<OrderSend>(),
                };
                model.ExpressList.ForEach(x =>
                {
                    post.OrderSend.Add(new OrderSend()
                    {
                        ExpressCompanyID = x.ExpressCompanyID,
                        ExpressNo = x.ExpressNumber,
                    });
                });

                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Order_Send, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 用于开普勒订单MQ接受失败后的异常处理，一键将订单置已发货状态
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public ActionResult JDCPTManulSend(long orderID)
        {
            try
            {
                var post = new OrderUpdate()
                {
                    OrderID = orderID,
                };

                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Order_JDCPTManul, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 京东速配发货
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public ActionResult JDSend(OrderJDSendModel model)
        {
            try
            {
                var post = new OrderJDSend()
                {
                    OrderID = model.JDFaHuoOrderId,
                    WaybillCount = model.WaybillCount,
                    Weight = model.Weight,
                    Volume = model.Volume,
                    PickUpStartTime = model.PickUpStartTime,
                    PickUpEndTime = model.PickUpEndTime,
                    ExpectFinishTime = model.ExpectFinishTime,
                    GoodsType = model.GoodsType,
                    MallID = model.MallID,
                };

                var result = CMSAPIClient._client.Post<OrderJDSend, Result>(CMSAPIUrlConfig.OrderJDSend, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 京东速配发货
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public ActionResult JDSendCancel(OrderJDSendCancelModel model)
        {
            try
            {
                var post = new OrderJDSendCancel()
                {
                    OrderID = model.JDFahuoOrderId,
                };

                var result = CMSAPIClient._client.Post<OrderJDSendCancel, Result>(CMSAPIUrlConfig.OrderJDSendCancel, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 订单备注
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderList)]
        public ActionResult AddOrUpdateOrderNote(OrderNoteModel model)
        {
            try
            {
                var post = new Order()
                {
                    ID = model.OrderNoteOrderId,
                    MallID = MallID,
                    Note = model.OrderNote
                };

                var result = CMSAPIClient._client.Post<Order, Result>(CMSAPIUrlConfig.Order_AddOrUpdateOrderNote, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 发货后 变更物流信息
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public ActionResult UpdateExpress(OrderUpdateExpressModel model)
        {
            try
            {
                var post = new OrderUpdateExpress()
                {
                    MallID = model.MallID,
                    OrderID = model.UpdateExpressOrderId,
                    OldExpressID = model.OldExpressID,
                    NewOrderSend = new OrderSend()
                    {
                        ExpressCompanyID = model.NewOrderSend.ExpressCompanyID,
                        ExpressNo = model.NewOrderSend.ExpressNumber,
                    },
                };

                var result = CMSAPIClient._client.Post<OrderUpdateExpress, Result>(CMSAPIUrlConfig.Order_UpdateExpress, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 订单确认
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [HttpPost]
        public ActionResult Accept(long orderID, long mallID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID,
                    MallID = mallID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Order_Accept, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 批量受理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [HttpPost]
        public ActionResult AcceptBatch(OrderAcceptBatchRequest request)
        {
            var result = CMSAPIClient._client.Post<OrderAcceptBatchRequest, Result>(CMSAPIUrlConfig.Order_AcceptBatch, request);

            return Json(result);

        }

        /// <summary>
        /// 一键受理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAcceptAll)]
        [HttpPost]
        public ActionResult AcceptAll(OrderSearch request)
        {
            var result = CMSAPIClient._client.Post<OrderSearch, Result>(CMSAPIUrlConfig.Order_AcceptAll, request);

            return Json(result);

        }

        /// <summary>
        /// 第三方订单重试
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [HttpPost]
        public ActionResult Retry3TPPay(long orderID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Order_Retry3TPPay, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 发券失败后的重试
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [HttpPost]
        public ActionResult RetrySendCoupon(long orderID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Order_RetrySendCoupon, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 通知用户申请退款-用于京东速配下单失败，无人接单的情况，会全额退款和运费
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [HttpPost]
        public ActionResult InformUserToReturn(long orderID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID,
                    MallID = MallID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Order_InformUserToReturn, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 商家确认收货，并通知用户C端发起退款，用于用户拒收的情况，仅退商品金额，不退运费
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        [HttpPost]
        public ActionResult InboundOrder(long orderID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Order_InboundOrder, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 历史记录
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public ActionResult History(long orderID)
        {
            var pars = new Dictionary<string, string>();
            pars.Add("orderID", orderID.ToString());
            pars.Add("mallID", MallID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<OrderHistory>>>(CMSAPIUrlConfig.Order_History, pars);
            if (result.Code != CodeEnum.Success)
            {
                return Json(new { AlertMessage = result.Message });
            }
            return View(result.Data);
        }


        /// <summary>
        /// 订单历史明细
        /// </summary>
        /// <param name="historyID"></param>
        /// <returns></returns>
        public ActionResult HistoryDetail(string historyID)
        {
            var pars = new Dictionary<string, string>();
            pars.Add("historyID", historyID);
            pars.Add("mallID", MallID.ToString());
            var result = CMSAPIClient._client.Get<Result<OrderHistory>>(CMSAPIUrlConfig.Order_HistoryDetail, pars);
            return View(result.Data);
        }

        #region 手动修改订单的明细自提有效期时间
        public ActionResult SetOrderDetailPickUpEndTime(long id)
        {
            if (Identity.CMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                var result = CMSAPIClient._client.Get<Result>("order/SetOrderDetailPickUpEndTime?id=" + id);
                return Json(result);
            }
            else
            {
                return Json("不能访问");
            }
        }

        #endregion

        /// <summary>
        /// 查询发券明细
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public JsonResult GetCouponDetailList(long orderID, long mallId)
        {
            var api = string.Format(CMSAPIUrlConfig.Order_GetCouponDetailList, orderID) + "&mallId=" + mallId;
            var result = CMSAPIClient._client.Get<Result<CouponOrderDetailDomain>>(api);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new { success = true, model = result.Data });
            }
            else
            {
                return Json(new { success = false, msg = "查询失败" });
            }
        }

        /// <summary>
        /// 提货日志
        /// </summary>
        /// <param name="orderDetailPickUpId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliveryCouponDetail)]
        [HttpPost]
        public ActionResult DeliveryLog(long orderId, long orderDetailId, long mallId)
        {
            var url = $"{CMSAPIUrlConfig.DeliveryCoupon_Log}?orderId={orderId}&orderDetailId={orderDetailId}&mallId={mallId}";
            var result = CMSAPIClient._client.Get<Result<List<DeliveryLog>>>(url);
            ViewBag.logs = result.Data;
            return View();
        }

        /// <summary>
        /// 京东速配单 转成普通物流订单
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        [HttpPost]
        public JsonResult JDSendToOrdinary(JDSendToOrdinaryRequest request)
        {
            var result = CMSAPIClient._client.Post<JDSendToOrdinaryRequest, Result>(CMSAPIUrlConfig.Order_JDSendToOrdinary, request);
            return Json(result);
        }


        #region 微信物流助手


        /// <summary>
        /// 线上发货
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult DeliveryOnline(OnlineDeliveryRequest request)
        {
            var result = CMSAPIClient._client.Post<OnlineDeliveryRequest, Result>(CMSAPIUrlConfig.Order_DeliveryOnline, request);
            return Json(result);
        }

        /// <summary>
        /// 线上发货
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetOrderOnlieDelivery(GetOrderOnlieDeliveryRequest request)
        {
            var result = CMSAPIClient._client.Post<GetOrderOnlieDeliveryRequest, Result<GetOrderOnlieDeliveryModel>>(CMSAPIUrlConfig.Order_GetOrderOnlieDelivery, request);
            return Json(result);
        }

        /// <summary>
        /// 运单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public JsonResult OnlieDeliveryCancel(long mallId, long shopId, long orderId)
        {
            var result = CMSAPIClient._client.Post<object, Result<GetOrderOnlieDeliveryModel>>(CMSAPIUrlConfig.Order_OnlineDeliveryCancel + "?mallId=" + mallId + "&shopId=" + shopId + "&orderId=" + orderId, new object());
            return Json(result);
        }

        #endregion

        #region 公共商品库
        /// <summary>
        /// 订单首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OrderList)]
        public ActionResult PCLIndex(long shopID = 0, string groupOrderNo = "")
        {
            var model = new OrderIndexModel();
            var result = CMSAPIClient._client.Get<Result<List<ExpressCompany>>>(CMSAPIUrlConfig.Express_Companys);

            model.ExpressCompanys = result.Data.Where(r => r.Status == Status.Normal).ToList();


            if (IsPCLUser)
            {
                var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);
                model.Malls = resultMalls.Data ?? new List<MallInfoModel>();

                //获取所有的渠道信息
                var url = string.Format(CMSAPIUrlConfig.PCL_GetChannels, 0);
                var rusultChannels = CMSAPIClient._client.Get<Result<ProductChannelDomain>>(url);

                model.ProductChannels = rusultChannels.Data?.ProductChannels ?? new List<ProductChannelModel>();
            }
            ViewBag.GroupOrderNo = groupOrderNo;
            ViewBag.MallID = MallID;
            return View("Index", model);
        }

        /// <summary>
        /// 公共商品库 订单列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OrderList)]
        public ActionResult OrdersForPCL(OrderSearch model)
        {
            try
            {
                var viewModel = new OrdersModel();
                var result = CMSAPIClient._client.Post<OrderSearch, Result<OrderDomain>>(CMSAPIUrlConfig.PCL_Order_Search, model);
                ViewBag.IsPCL = 1;
                if (result.Code == CodeEnum.Success)
                {

                    viewModel.OrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.OrderCount, "Order.getOrderList({0})");
                    return View("Orders", viewModel);
                }
                else
                {
                    throw result.Exception ?? new Exception(result.Message);
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 订单明细
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OrderList)]
        public ActionResult OrderDetailPCL(long ID, long mallID = 0, long shopID = 0)
        {
            var api = string.Format(CMSAPIUrlConfig.PCL_Order_Get, ID, mallID, shopID);
            var result = CMSAPIClient._client.Get<Result<OrderRoot>>(api);
            if (result.Code == CodeEnum.Success)
            {
                return View("OrderDetail", result.Data);
            }
            else
            {
                throw result.Exception ?? new Exception(result.Message);
            }
        }

        /// <summary>
        /// 订单快递
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OrderList)]
        public ActionResult OrderExpressPCL(long orderID, long mallID, long shopID = 0, long returnOrderID = 0, long expressID = 0)
        {
            ViewBag.mallID = mallID;
            try
            {
                #region 获取所有的物流公司

                var expressCompanys = CMSAPIClient._client.Get<Result<List<ExpressCompany>>>(CMSAPIUrlConfig.Express_Companys);

                ViewBag.ExpressCompanys = expressCompanys.Data.Where(r => r.Status == Status.Normal).ToList();

                #endregion

                #region 获取订单信息
                var api = string.Format(CMSAPIUrlConfig.PCL_Order_Get, orderID, mallID, shopID);
                var orderResult = CMSAPIClient._client.Get<Result<OrderRoot>>(api);
                ViewBag.Order = null;
                if (orderResult.Code == CodeEnum.Success && orderResult.Data != null && orderResult.Data.Order != null)
                {
                    ViewBag.Order = orderResult.Data.Order;
                }
                #endregion

                #region 获取物流信息
                var data = new Dictionary<string, string>();
                data.Add("orderID", orderID.ToString());
                data.Add("mallID", mallID.ToString());
                data.Add("returnOrderID", returnOrderID.ToString());
                var result = CMSAPIClient._client.Get<Result<OrderExpress>>(CMSAPIUrlConfig.PCL_Order_OrderExpress, data);
                if (result.Code == CodeEnum.Success)
                {
                    var returnData = result.Data.OrderExpressModelList[0];//默认返回第一个
                    if (expressID != 0 && result.Data.OrderExpressModelList.Where(x => x.Express.ID == expressID).FirstOrDefault() != null)
                    {
                        returnData = result.Data.OrderExpressModelList.Where(x => x.Express.ID == expressID).FirstOrDefault();
                    }
                    ViewBag.OrderExpressModelList = result.Data.OrderExpressModelList;

                    ViewBag.IsPCL = IsPCLUser ? 1 : 0;

                    ViewBag.isReturnOrderExpress = returnOrderID > 0 ? true : false;

                    return View("OrderExpress", returnData);
                }
                else
                {
                    throw result.Throw();
                }
                #endregion


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 历史记录
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public ActionResult HistoryPCL(long orderID)
        {
            var pars = new Dictionary<string, string>();
            pars.Add("orderID", orderID.ToString());
            pars.Add("mallID", MallID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<OrderHistory>>>(CMSAPIUrlConfig.PCL_Order_History, pars);
            if (result.Code != CodeEnum.Success)
            {
                return Json(new { AlertMessage = result.Message });
            }
            return View("History", result.Data);
        }


        /// <summary>
        /// 订单历史明细
        /// </summary>
        /// <param name="historyID"></param>
        /// <returns></returns>
        public ActionResult HistoryDetailPCL(string historyID)
        {
            var pars = new Dictionary<string, string>();
            pars.Add("historyID", historyID);
            pars.Add("mallID", MallID.ToString());
            var result = CMSAPIClient._client.Get<Result<OrderHistory>>(CMSAPIUrlConfig.PCL_Order_HistoryDetail, pars);
            return View("HistoryDetail", result.Data);
        }

        /// <summary>
        /// 查询发券明细
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public JsonResult GetCouponDetailListPCL(long orderID, long mallId)
        {
            var api = string.Format(CMSAPIUrlConfig.PCL_Order_GetCouponDetailList, orderID) + "&mallId=" + mallId;
            var result = CMSAPIClient._client.Get<Result<CouponOrderDetailDomain>>(api);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new { success = true, model = result.Data });
            }
            else
            {
                return Json(new { success = false, msg = "查询失败" });
            }
        }


        /// <summary>
        /// 订单确认
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        public ActionResult AcceptPCL(long orderID, long mallID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID,
                    MallID = mallID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.PCL_Order_Accept, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 通知用户申请退款-用于京东速配下单失败，无人接单的情况，会全额退款和运费
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        public ActionResult InformUserToReturnPCL(long orderID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.PCL_Order_InformUserToReturn, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 订单评论
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult OrderCommentPCL(long orderID)
        {
            try
            {
                var data = new Dictionary<string, string>();
                data.Add("orderID", orderID.ToString());
                data.Add("mallID", MallID.ToString());
                var result = CMSAPIClient._client.Get<Result<OrderComment>>(CMSAPIUrlConfig.PCL_Order_Comment, data);
                if (result.Code == CodeEnum.Success)
                {
                    return View("OrderComment", result.Data);
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 发货
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult PCLSend(OrderSendModel model)
        {
            try
            {
                var post = new OrderUpdate()
                {
                    MallID = model.MallID,
                    OrderID = model.FaHuoOrderId,
                    OrderSend = new List<OrderSend>(),
                };
                model.ExpressList.ForEach(x =>
                {
                    post.OrderSend.Add(new OrderSend()
                    {
                        ExpressCompanyID = x.ExpressCompanyID,
                        ExpressNo = x.ExpressNumber,
                    });
                });

                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.PCL_Order_Send, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 订单导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OrderList)]
        public async Task<JsonResult> PCLExport(OrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderSearch, Result>(CMSAPIUrlConfig.PCL_Order_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 对账单导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OrderList)]
        public async Task<JsonResult> PCLAccountStatementExport(OrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderSearch, Result>(CMSAPIUrlConfig.PCL_AccountStatement_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 订单备注
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OrderList)]
        public ActionResult AddOrUpdateOrderNoteForPCL(OrderNoteModel model)
        {
            try
            {
                var post = new Order()
                {
                    ID = model.OrderNoteOrderId,
                    MallID = MallID,
                    Note = model.OrderNote
                };

                var result = CMSAPIClient._client.Post<Order, Result>(CMSAPIUrlConfig.PCL_Order_AddOrUpdateOrderNote, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        #endregion

        #region 集团层

        /// <summary>
        /// 订单首页
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult GroupIndex(string groupOrderNo = "")
        {
            var model = new OrderIndexModel();
            var result = CMSAPIClient._client.Get<Result<List<ExpressCompany>>>(CMSAPIUrlConfig.Express_Companys);

            model.ExpressCompanys = result.Data.Where(r => r.Status == Status.Normal).ToList();


            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Group_Order_GetOpenedMalls + GroupID);
            model.Malls = resultMalls.Data ?? new List<MallInfoModel>();

            //获取所有的渠道信息
            var url = string.Format(CMSAPIUrlConfig.Group_GetChannels, 0) + GroupID;
            var rusultChannels = CMSAPIClient._client.Get<Result<ProductChannelDomain>>(url);

            model.ProductChannels = rusultChannels.Data?.ProductChannels ?? new List<ProductChannelModel>();
            ViewBag.GroupOrderNo = groupOrderNo;
            ViewBag.MallID = MallID;
            return View("Index", model);
        }

        /// <summary>
        /// 公共商品库 订单列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult OrdersForGroup(OrderSearch model)
        {
            model.GroupID = GroupID;
            try
            {
                var viewModel = new OrdersModel();
                var result = CMSAPIClient._client.Post<OrderSearch, Result<OrderDomain>>(CMSAPIUrlConfig.Group_Order_Search, model);
                ViewBag.IsPCL = 1;
                if (result.Code == CodeEnum.Success)
                {

                    viewModel.OrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.OrderCount, "Order.getOrderList({0})");
                    return View("Orders", viewModel);
                }
                else
                {
                    throw result.Exception ?? new Exception(result.Message);
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 订单明细
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult OrderDetailGroup(long ID, long mgroupID, long mallID = 0, long shopID = 0)
        {
            var api = string.Format(CMSAPIUrlConfig.Group_Order_Get, ID, mallID, shopID, GroupID);
            var result = CMSAPIClient._client.Get<Result<OrderRoot>>(api);
            if (result.Code == CodeEnum.Success)
            {
                return View("OrderDetail", result.Data);
            }
            else
            {
                throw result.Exception ?? new Exception(result.Message);
            }
        }

        /// <summary>
        /// 订单快递
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult OrderExpressGroup(long orderID, long mgroupID, long mallID, long shopID = 0, long returnOrderID = 0, long expressID = 0)
        {
            ViewBag.mallID = mallID;
            try
            {
                #region 获取所有的物流公司

                var expressCompanys = CMSAPIClient._client.Get<Result<List<ExpressCompany>>>(CMSAPIUrlConfig.Express_Companys);

                ViewBag.ExpressCompanys = expressCompanys.Data.Where(r => r.Status == Status.Normal).ToList();

                #endregion

                #region 获取订单信息
                var api = string.Format(CMSAPIUrlConfig.Group_Order_Get, orderID, mallID, shopID, GroupID);
                var orderResult = CMSAPIClient._client.Get<Result<OrderRoot>>(api);
                ViewBag.Order = null;
                if (orderResult.Code == CodeEnum.Success && orderResult.Data != null && orderResult.Data.Order != null)
                {
                    ViewBag.Order = orderResult.Data.Order;
                }
                #endregion

                #region 获取物流信息
                var data = new Dictionary<string, string>();
                data.Add("orderID", orderID.ToString());
                data.Add("mallID", mallID.ToString());
                data.Add("groupID", GroupID.ToString());
                data.Add("returnOrderID", returnOrderID.ToString());
                var result = CMSAPIClient._client.Get<Result<OrderExpress>>(CMSAPIUrlConfig.Group_Order_OrderExpress, data);
                if (result.Code == CodeEnum.Success)
                {
                    var returnData = result.Data.OrderExpressModelList[0];//默认返回第一个
                    if (expressID != 0 && result.Data.OrderExpressModelList.Where(x => x.Express.ID == expressID).FirstOrDefault() != null)
                    {
                        returnData = result.Data.OrderExpressModelList.Where(x => x.Express.ID == expressID).FirstOrDefault();
                    }
                    ViewBag.OrderExpressModelList = result.Data.OrderExpressModelList;

                    ViewBag.IsPCL = IsPCLUser ? 1 : 0;

                    ViewBag.isReturnOrderExpress = returnOrderID > 0 ? true : false;

                    return View("OrderExpress", returnData);
                }
                else
                {
                    throw result.Throw();
                }
                #endregion


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 订单导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<JsonResult> GroupExport(OrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderSearch, Result>(CMSAPIUrlConfig.Group_Order_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 对账单导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<JsonResult> GroupAccountStatementExport(OrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderSearch, Result>(CMSAPIUrlConfig.Group_AccountStatement_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 订单确认
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult AcceptGroup( long orderID, long mallID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID,
                    MallID = mallID,
                    GroupID = GroupID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Group_Order_Accept, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 批量受理
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupOrder)]

        public ActionResult AcceptBatchForGroup(OrderAcceptBatchRequest request)
        {
            var result = CMSAPIClient._client.Post<OrderAcceptBatchRequest, Result>(CMSAPIUrlConfig.Group_Order_AcceptBatch, request);

            return Json(result);

        }

        /// <summary>
        /// 通知用户申请退款-用于京东速配下单失败，无人接单的情况，会全额退款和运费
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult InformUserToReturnGroup(long orderID)
        {
            try
            {
                var orderUpdate = new OrderUpdate()
                {
                    OrderID = orderID,
                    GroupID = GroupID
                };
                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Group_Order_InformUserToReturn, orderUpdate);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 发货
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult GroupSend(OrderSendModel model)
        {
            try
            {
                var post = new OrderUpdate()
                {
                    MallID = model.MallID,
                    GroupID=model.GroupID,
                    OrderID = model.FaHuoOrderId,
                    OrderSend = new List<OrderSend>(),
                };
                model.ExpressList.ForEach(x =>
                {
                    post.OrderSend.Add(new OrderSend()
                    {
                        ExpressCompanyID = x.ExpressCompanyID,
                        ExpressNo = x.ExpressNumber,
                    });
                });

                var result = CMSAPIClient._client.Post<OrderUpdate, Result>(CMSAPIUrlConfig.Group_Order_Send, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 发货后 变更物流信息
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult UpdateExpressForGroup(OrderUpdateExpressModel model)
        {
            try
            {
                var post = new OrderUpdateExpress()
                {
                    MallID = model.MallID,
                    OrderID = model.UpdateExpressOrderId,
                    GroupID=model.GroupID,
                    OldExpressID = model.OldExpressID,
                    
                    NewOrderSend = new OrderSend()
                    {
                        ExpressCompanyID = model.NewOrderSend.ExpressCompanyID,
                        ExpressNo = model.NewOrderSend.ExpressNumber,
                    },
                };

                var result = CMSAPIClient._client.Post<OrderUpdateExpress, Result>(CMSAPIUrlConfig.Group_Order_UpdateExpress, post);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Throw();
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 历史记录
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult HistoryGroup(long orderID)
        {
            var pars = new Dictionary<string, string>();
            pars.Add("orderID", orderID.ToString());
            pars.Add("mallID", MallID.ToString());
            pars.Add("groupID", GroupID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<OrderHistory>>>(CMSAPIUrlConfig.Group_Order_History, pars);
            if (result.Code != CodeEnum.Success)
            {
                return Json(new { AlertMessage = result.Message });
            }
            return View("History", result.Data);
        }


        /// <summary>
        /// 订单历史明细
        /// </summary>
        /// <param name="historyID"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult HistoryDetailGroup(string historyID)
        {
            var pars = new Dictionary<string, string>();
            pars.Add("historyID", historyID);
            pars.Add("mallID", MallID.ToString());
            pars.Add("groupID", GroupID.ToString());
            var result = CMSAPIClient._client.Get<Result<OrderHistory>>(CMSAPIUrlConfig.Group_Order_HistoryDetail, pars);
            return View("HistoryDetail", result.Data);
        }

        #endregion
    }
}