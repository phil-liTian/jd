using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.CPT;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 退单
    /// </summary>
    public class ReturnOrderService
    {
        #region 退款相关

        #region 申请退单（对已支付订单，根据订单（各商家订单），做退单）
        /// <summary>
        /// 获取退款订单相关信息  -- 老逻辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ResponseModel<OrderSModel> GetOrderById(long mallID, long uid, long orderId)
        {
            ResponseModel<OrderSModel> response = new ResponseModel<OrderSModel>();
            var order = OrderBusiness.GetInstance.GetOrderById(mallID, uid, orderId);
            response.Data = ModelConverter.ConvertObject<Order, OrderSModel>(order);
            return response;
        }

        /// <summary>
        /// 获取退款订单相关信息  -新逻辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderDetailSModel>> GetOrderDetailById(long mallID, long uid, long orderDetailId)
        {
            ResponseModel<OrderDetailSModel> response = new ResponseModel<OrderDetailSModel>();
            var orderDetails = OrderBusiness.GetInstance.GetOrderDetailByDetailID(orderDetailId);
            var orderDetail = orderDetails.FirstOrDefault(x => x.ID == orderDetailId);
            var order = OrderBusiness.GetInstance.GetOrderById(mallID, uid, orderDetail.OrderID);
            //备货后判断是否允许退款
            if (order.DeliverType == DeliverType.StorePickup && order.IsOpenStockUp && order.OrderStatus == OrderStatus.Accepted && !order.IsOpenRefund)
            {
                response.Code = CodeEnum.Error;
                response.Message = "商家已经备货，暂不支持退款，可与商家进一步沟通";
                return response;
            }
            Photo photo = PhotoBusiness.GetInstance.GetPhotoList(orderDetail.ProductID, PhotoType.ProductPhoto).FirstOrDefault();
            //获取新的商品单价
            GetNewSalePrice(orderDetail, order);

            //是否支持按数量退款
            var canRefundSingle = ReturnOrderBusiness.GetInstance.CanSingleRefund(orderDetail);

            response.Data = ModelConverter.ConvertObject<OrderDetail, OrderDetailSModel>(orderDetail);
            if (photo != null)
            {
                response.Data.ProductPhoto = photo.Url;
            }
            if (order.OrderType == OrderType.Custom || order.OrderType == OrderType.CustomCreation)
            {
                string img = CustomService.GetInstance.GetProductImg(orderDetail.OrderID, orderDetailId);
                if (!string.IsNullOrWhiteSpace(img))
                {
                    response.Data.ProductPhoto = img;
                }
            }

            response.Data.ProductSource3TP = order.ProductSource3TP;
            response.Data.CanRefundSingle = canRefundSingle;
            response.Data.IsAllowReturn = true;

            #region 校验是否可退款

            if (order.ProductSource3TP == ProductSource3TP.JDCPT)
            {
                #region 开普勒售后校验
                var skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, orderDetailId, ProductSource3TP.JDCPT);

                var res = JDCPTBusiness.GetInstance.CanRefund(orderDetail, skuMapping);
                if (res.Code != CodeEnum.Success)
                {
                    response.Data.IsAllowReturn = false;
                    response.Message = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通。";
                    return response;
                }

                #endregion
            }

            #region 京东全球购售后检查
            if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                Result canRefund = JDWorldwideBusiness.GetInstance.CanRefund(order);
                if (canRefund.Code != CodeEnum.Success)
                {
                    response.Data.IsAllowReturn = false;
                    response.Message = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通。";
                    return response;
                }
            }
            #endregion

            if (order.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                #region 开普勒售后校验
                var skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, orderDetailId, ProductSource3TP.JDVOP);

                var res = JDVOPBusiness.GetInstance.CanRefund(orderDetail, skuMapping);
                if (res.Code != CodeEnum.Success)
                {
                    response.Data.IsAllowReturn = false;
                    response.Message = "抱歉，该商品暂不支持售后申请，可与商户进一步沟通。";
                    return response;
                }

                #endregion
            }

            #endregion

            #region 京东国际售后检查
            if (order.ProductSource3TP == ProductSource3TP.JDInternational)
            {
                Result canRefund = JDHKBusiness.GetInstance.CanRefund(order.PayTime, order.ThirdPartyOrderStatus);
                if (canRefund.Code != CodeEnum.Success)
                {
                    response.Data.IsAllowReturn = false;
                    response.Message = canRefund.Message;
                    return response;
                }
            }
            #endregion

            #region 校验可退款数量
            //获取转赠数量 转赠后不可以申请售后
            int giftQuantity = GiftBusiness.GetInstance.GetGiftQuantity(order, orderDetail);
            response.Data.MaxRefundQuantity = response.Data.Quantity - response.Data.BackQuantity - giftQuantity;
            if (order.DeliverType == DeliverType.StorePickup && order.OrderStatus != OrderStatus.Accomplished)
            {
                var pickUps = OrderDetailPickUpBusiness.GetInstance.GetList(new List<long> { orderDetail.ID });
                if (pickUps.Count > 0)
                {
                    response.Data.MaxRefundQuantity = pickUps[0].Quantity - pickUps[0].PickUpQuantity;
                }
            }
            if (orderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                var validBuis = OrderCouponBusiness.GetInstance.GetCanFreezeBusinessIds(order.MallID, order.UID, orderDetail.ID);
                if (validBuis.Code == CodeEnum.Success && validBuis.Data.Count > 0)
                {
                    response.Data.MaxRefundQuantity = validBuis.Data.Count;//可支持的退款数量
                    if (response.Data.MaxRefundQuantity > 0 && response.Data.Quantity - response.Data.BackQuantity > response.Data.MaxRefundQuantity)
                    {
                        response.Data.SubTotalPrice = Math.Floor(response.Data.SubTotalPrice * response.Data.MaxRefundQuantity * 100 / (response.Data.Quantity - response.Data.BackQuantity)) / 100M;
                        response.Data.SubTotalPrice2 = (double)response.Data.SubTotalPrice;
                        response.Data.SubTotalPoints = Math.Floor(response.Data.SubTotalPoints * response.Data.MaxRefundQuantity / (response.Data.Quantity - response.Data.BackQuantity));
                        response.Data.SubTotalPoints2 = (double)response.Data.SubTotalPoints;
                    }
                }
                else
                {
                    response.Data.MaxRefundQuantity = 0;//校验失败时，不支持退款
                }
            }
            if (order.ProductSource3TP == ProductSource3TP.XKCUN && orderDetail.ProductPrepaidType == ProductPrepaidType.Virtual && order.OrderStatus != OrderStatus.Payed)
            {
                var skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, orderDetail.ID, ProductSource3TP.XKCUN);
                Result<List<string>> xkcunResult = await ReturnOrderBusiness.GetInstance.CheckXKCUNBackQuantity(order, orderDetail, 0, skuMapping);
                if (xkcunResult.Code != CodeEnum.Success)
                {
                    response.Data.MaxRefundQuantity = 0;//校验失败时，不支持退款
                }
                else
                {
                    response.Data.MaxRefundQuantity = xkcunResult.Data.Count();
                    if (response.Data.MaxRefundQuantity > 0 && response.Data.Quantity - response.Data.BackQuantity > response.Data.MaxRefundQuantity)
                    {
                        response.Data.SubTotalPrice = Math.Floor(response.Data.SubTotalPrice * response.Data.MaxRefundQuantity * 100 / (response.Data.Quantity - response.Data.BackQuantity)) / 100M;
                        response.Data.SubTotalPrice2 = (double)response.Data.SubTotalPrice;
                    }
                }
            }

            #endregion

            response.Data.ShowPostFee = order.PostFee > 0;//只有大于0 的时候展示C端才会有展示运费

            //申请售后的订单不退运费
            if (response.Data.ShowPostFee && order.OrderStatus != OrderStatus.Accomplished)
            {
                //只有明确是最后一个SKU申请退款时才会展示退运费
                if (orderDetails.Where(x => !x.IsAllRefund && x.ID != orderDetail.ID).Count() > 0)
                {
                    response.Data.PostFee = 0;//等于0 的时候不展示运费 展示文字提示
                }
                else
                {
                    response.Data.PostFee = order.PostFee;
                }
            }
            response.Data.PointsCashTips = GetPointsCashTips(order, orderDetail);

            return response;
        }

        /// <summary>
        /// 积分抵现退款文案展示
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        private string GetPointsCashTips(Order order, OrderDetail orderDetail)
        {
            string tips = "";
            var orderPromotion = OrderBusiness.GetInstance.GetOrderPromotionDetail(orderDetail);
            var promotionItem = orderPromotion?.PromotionItems?.FirstOrDefault(x => x.Type == PromotionType.PointsCash && x.PromotionPoints != 0) ?? null;
            if (promotionItem == null) { return tips; }
            var act = PointsCashActivityBusiness.Instance.GetById(order.MallID, promotionItem.RefId);

            //不上线 不展示
            if (act == null || !act.IsOnline) { return tips; }
            //没有添加笔数限制 不展示
            if (!act.ActivityLimit.HasValue && !act.DailyLimit.HasValue) { return tips; }

            if (orderPromotion?.PromotionItems?.Exists(x => x.Type == PromotionType.PointsCash && x.PromotionPoints == 0) ?? false)
            {
                return tips;
            }
            tips = "部分退款时不退积分抵现次数";
            return tips;
        }


        /// <summary>
        /// 获取售后原因
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public ResponseModel<GetApplyReasonResponse> GetApplyReason(long mallID, long uid, long orderDetailId)
        {
            ResponseModel<GetApplyReasonResponse> response = new ResponseModel<GetApplyReasonResponse>()
            {
                Data = new GetApplyReasonResponse()
            };

            var orderDetail = OrderBusiness.GetInstance.GetOrderDetailByID(orderDetailId);

            var order = OrderBusiness.GetInstance.GetOrderById(mallID, uid, orderDetail.OrderID);

            if (order.ProductSource3TP == ProductSource3TP.JDCPT || order.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                var skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, orderDetailId, order.ProductSource3TP);
                //开普勒商品，由接口获取售后原因
                var cptApplyReasonRes = JDCPTBusiness.GetInstance.GetApplyReason(orderDetail, skuMapping, order.ProductSource3TP);

                foreach (var item in cptApplyReasonRes)
                {
                    response.Data.ApplyReasonList.Add(ModelConverter.ConvertObject<CPT_GetSaleReasonBModel, ApplyReason>(item));
                }
            }
            else if (order.DataSource == Mc.Mall.Enum.DataSource.TiktokApplet)
            {
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 401, ApplyReasonName = "临时有事，我不想要了", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 402, ApplyReasonName = "买错了/买多了/买少了", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 403, ApplyReasonName = "地址/电话填写错误", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 404, ApplyReasonName = "配送时间太长", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 999, ApplyReasonName = "其他原因（需填写备注）", NeedUploadPic = false });
            }
            else
            {
                //if (order.OrderType == OrderType.Custom && (order.OrderStatus != OrderStatus.Accepted && order.OrderStatus != OrderStatus.Send)) {
                //    response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 1, ApplyReasonName = "七天无理由退换货", NeedUploadPic = false });
                //}
                //if (!CustomHelper.IsCustomOrder(order.OrderType))
                //{
                //    response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 1, ApplyReasonName = "七天无理由退换货（特殊商品除外）", NeedUploadPic = false });
                //}
                //response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 2, ApplyReasonName = "商品有破损", NeedUploadPic = false });
                //response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 3, ApplyReasonName = "款式颜色不对", NeedUploadPic = false });
                //response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 4, ApplyReasonName = "买多了/买错了", NeedUploadPic = false });
                //response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 5, ApplyReasonName = "空包裹/少货", NeedUploadPic = false });
                //response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 6, ApplyReasonName = "后悔了，不想要了", NeedUploadPic = false });
                //response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 7, ApplyReasonName = "认为是假货", NeedUploadPic = false });
                //response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 8, ApplyReasonName = "其他(请在下方退款说明中写明)", NeedUploadPic = false });

                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 1, ApplyReasonName = "商品无货", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 2, ApplyReasonName = "送达时间不符合要求", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 3, ApplyReasonName = "不想要了", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 4, ApplyReasonName = "商品与描述不符", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 5, ApplyReasonName = "商品错选/多选", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 6, ApplyReasonName = "地址/电话等填写错误", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 7, ApplyReasonName = "货物破损已拒签", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 8, ApplyReasonName = "没用/少用/错用优惠", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 9, ApplyReasonName = "收到商品破损", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 10, ApplyReasonName = "卖家发错货", NeedUploadPic = false });
                response.Data.ApplyReasonList.Add(new ApplyReason() { ApplyReasonId = 11, ApplyReasonName = "质量问题", NeedUploadPic = false });
            }
            return response;
        }

        /// <summary>
        /// 获取新的商品单价
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        private void GetNewSalePrice(OrderDetail orderDetail, Order order)
        {
            var orderPromotionDetail = OrderBusiness.GetInstance.GetOrderPromotionDetail(orderDetail, OrderPromotionDetailType.Order);
            if (orderDetail.OrlSalePrice.HasValue && orderPromotionDetail != null && orderPromotionDetail.PromotionItems != null)
            {
                orderDetail.SalePrice = Math.Floor(orderDetail.SubTotalPrice * 100 / orderDetail.Quantity) / 100;
                orderDetail.Points = Math.Floor(orderDetail.SubTotalPoints / orderDetail.Quantity);

            }
            //定制版本不展示积分
            if (CustomHelper.IsCustomOrder(order.OrderType))
            {
                orderDetail.Points = 0;
                orderDetail.SubTotalPoints = 0;
                orderDetail.SubTotalPoints2 = 0;
            }
        }

        /// <summary>
        /// 申请退单（对已支付订单，根据订单（各商家订单），做退单）
        /// </summary>
        /// <param name="uid">uid</param>
        /// <param name="mallId">商场Id</param>
        ///<param name="orderId">订单Id</param>
        ///<param name="returnNote">退货说明</param>
        ///<param name="returnReason">退款原因</param>
        ///<param name="backQuantity"></param>
        /// <returns></returns>
        public async Task<ResponseModel<ApplyReturnOrderModel>> ApplyReturnOrder(long uid, long mallId, long orderId, long orderDetailId, int backQuantity, string returnNote, string returnReason, bool toShoppingCart = false, int returnReasonId = 0, string msgAuthApplyId = "")
        {
            var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
            ResponseModel<ApplyReturnOrderModel> response = new ResponseModel<ApplyReturnOrderModel>();
            var userName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);
            var result = await ReturnOrderBusiness.GetInstance.ApplyReturnOrder(uid, userName, mallId, orderId, orderDetailId, backQuantity, returnNote, returnReason, returnReasonId, msgAuthApplyId);
            response.Code = result.Code;
            response.Message = result.Message;
            if (result.Code != CodeEnum.Success)
            {
                return response;
            }
            response.Data = ModelConverter.ConvertObject<ReturnOrder, ApplyReturnOrderModel>(result.Data.ReturnOrder);
            if (result.Code == CodeEnum.Success && toShoppingCart)
            {
                //把商品添加到用户的购物车 C端不管是否添加成功
                var orderDeatil = result.Data.OrderDetail;
                try
                {
                    //数量默认为1
                    ShoppingCartService.GetInstance.Add(uid, orderDeatil.ShopID, orderDeatil.ProductID, orderDeatil.PropertyValueIds, 1, "", "", mallId);
                }
                catch (Exception ex)
                {
                }

            }
            return response;
        }

        /// <summary>
        /// 用户-确认退货，填写物流单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="eCompany"></param>
        /// <param name="eNumber"></param>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public ResponseModel UserDelivered(long uid, long mallId, long eCompany, string eNumber, long returnOrderId)
        {
            var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
            ResponseModel response = new ResponseModel();
            var result = ReturnOrderBusiness.GetInstance.UserDelivered(uid, user.NickName, mallId, eCompany, eNumber, returnOrderId);
            response.Code = result.Code;
            response.Message = result.Message;
            return response;
        }

        /// <summary>
        /// 用户-取消退款
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        public ResponseModel CancelReturnOrder(long uid, long mallId, long returnOrderId)
        {
            var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
            ResponseModel response = new ResponseModel();
            var result = ReturnOrderBusiness.GetInstance.CancelReturnOrder(uid, user.NickName, mallId, returnOrderId, returmCustom: true);
            response.Code = result.Code;
            response.Message = result.Message;
            return response;
        }

        #endregion

        #region 退款详情

        /// <summary>
        /// 退款详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ResponseModel<ApplyRefundResponse> GetApplyReturnOrderDetail(long mallID, long uid, long returnOrderId, long orderId)
        {
            ResponseModel<ApplyRefundResponse> response = new ResponseModel<ApplyRefundResponse>();
            //获取当前退款申请信息
            var returnOrder = ReturnOrderBusiness.GetInstance.GetByOrderDetailId(mallID, uid, returnOrderId, orderId);

            if (returnOrder == null || returnOrder.ID == 0)
            {
                response.Code = CodeEnum.Error;
                response.Message = "获取数据出错，请刷新页面重试或联系系统管理员";
                return response;
            }
            //获取订单基本信息
            var order = OrderBusiness.GetInstance.GetOrderById(mallID, uid, returnOrder.OrderID);
            //获取商场配置信息
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(order.MallID);
            if (mallConfig == null)
            {
                mallConfig = new MallConfig();
            }

            var returnAddress = ReturnAddressBusiness.GetInstance.GetShopAddressByReturnOrderID(returnOrderId);

            #region 自动驳回时间
            DateTime? autoRejctTime = null;
            if (order.DeliverType == DeliverType.Logistics && returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct)
            {
                //仅支持猫酷订单
                if ((order.ProductSource3TP == ProductSource3TP.MallCoo || order.ProductSource3TP == ProductSource3TP.None))
                {
                    var autoRejectTask = ReturnOrderBusiness.GetInstance.GetOneAutoRejectTask(returnOrder.ID);
                    autoRejctTime = autoRejectTask?.AutoRejectTime;
                }
            }
            #endregion

            #region 拼接返回值
            ApplyRefundResponse applyRefund = new ApplyRefundResponse()
            {
                ApplyReturnTime = returnOrder.ApplyReturnTime,
                CheckReturnTime = returnOrder.CheckReturnTime,
                UserDeliveryTime = returnOrder.UserDeliveryTime,
                OrderNo = order.OrderNo,
                ReturnAmount = returnOrder.ReturnAmount,
                ReturnBonus = returnOrder.ReturnBonus,
                PayType = order.PayType,
                PayTypeName = DataDict.PayTypeFDict.GetValue(order.PayType) == null ? "个人" : DataDict.PayTypeFDict.GetValue(order.PayType),
                MemberPay = order.MemberPay,
                RejectReason = returnOrder.RejectReason,
                ReturnedTime = returnOrder.ReturnedTime,
                ReturnNote = returnOrder.ReturnNote,
                ReturnReason = returnOrder.ReturnReason,
                ShopName = returnOrder.ShopName,
                Province = order.Province,
                City = order.City,
                District = order.District,
                ZipCode = order.ZipCode,
                ReceiveAddress = order.ReceiveAddress,
                Receiver = order.Receiver,
                ReceiverPhone = order.ReceiverPhone,

                ReturnOrderStatus = returnOrder.ReturnOrderStatus,
                ReturnFailReason = returnOrder.ReturnFailReason,
                DeliverType = order.DeliverType,
                RefundText = mallConfig.RefundText,
                OrderStatus = order.OrderStatus,
                ECompnay = returnOrder.ECompany,
                ENumber = returnOrder.ENumber,
                CanCancelRefund = false,
                AutoRejectTime = returnOrder.ReturnOrderStatus == ReturnOrderStatus.Returned ? null : autoRejctTime,
                WriteLogistics = order.ProductSource3TP != ProductSource3TP.XKCUN
            };
            //酉无忌不展示积分
            if (CustomHelper.IsCustomOrder(order.OrderType))
            {
                applyRefund.ReturnBonus = 0;
            }
            if (string.IsNullOrEmpty(applyRefund.ReturnNote))
            {
                applyRefund.ReturnNote = "--";
            }

            if (returnAddress != null)
            {
                applyRefund.ShopContactName = returnAddress.Contact;
                applyRefund.ShopContactNumber = string.IsNullOrEmpty(returnAddress.Mobile) == false ? returnAddress.Mobile : returnAddress.Phone;
                applyRefund.ShopReceiveAddress = returnAddress.Province + returnAddress.City + returnAddress.District + returnAddress.Town + returnAddress.Address;
            }

            #region 是否可取消退款判断
            if (returnOrder.ReturnOrderStatus == ReturnOrderStatus.Request || (returnOrder.ReturnOrderStatus == ReturnOrderStatus.Approved))
            {
                applyRefund.CanCancelRefund = true;
            }

            ///京东订单，审核前1可取消退款；审核通过6后，仅当JD退款失败后，才能取消退款
            if (order.ProductSource3TP == ProductSource3TP.JD || order.ProductSource3TP == ProductSource3TP.JDCPT || order.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                applyRefund.CanCancelRefund = false;
                if (returnOrder.ReturnOrderStatus == ReturnOrderStatus.Request || (returnOrder.ReturnOrderStatus == ReturnOrderStatus.Approved && returnOrder.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.ReturnFail))
                {
                    applyRefund.CanCancelRefund = true;
                }
            }
            //京东全球购订单，在申请退款后，不能取消退款
            if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                applyRefund.CanCancelRefund = false;
            }

            #endregion
            applyRefund.BackPostFee = 0;
            //只有申请退款的情况下并且为最后一笔退货单才会展示运费 
            if (order.PostFee > 0 && returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount)
            {
                //获取退运费
                applyRefund.BackPostFee = GetReturnOrderPostFee(order, returnOrder);
            }
            //退未完成时，需要吧运费添加到ReturnAmount，退款完成时运费已经加入ReturnAmount中
            if (applyRefund.ReturnOrderStatus != ReturnOrderStatus.Returned && applyRefund.ReturnOrderStatus != ReturnOrderStatus.WaitReturn && applyRefund.ReturnOrderStatus != ReturnOrderStatus.ReturnFail)
            {
                applyRefund.ReturnAmount += applyRefund.BackPostFee;
            }
            //前端不展示退款失败，仅展示退款中
            if (applyRefund.ReturnOrderStatus == ReturnOrderStatus.ReturnFail)
            {
                applyRefund.ReturnOrderStatus = ReturnOrderStatus.WaitReturn;
            }
            response.Data = applyRefund;
            #endregion


            return response;
        }

        #endregion

        #endregion

        /// <summary>
        /// 获取退款单退运费
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        public decimal GetReturnOrderPostFee(Order order, ReturnOrder returnOrder)
        {
            var returnOrderDetail = OrderBusiness.GetInstance.GetReturnOrderDetail(order.ID, returnOrder.ReturnOrderDetailID);
            var orderDetails = OrderBusiness.GetInstance.GetDetailListByOrderId(order.ID);
            var orderDetail = orderDetails.FirstOrDefault(x => x.ID == returnOrder.OrderDetailID);
            var resturnPrice = Math.Floor(returnOrderDetail.BackQuantity * orderDetail.SubTotalPrice * 100 / orderDetail.Quantity) / 100;
            if (orderDetails.Where(x => !x.IsAllRefund && x.ID != orderDetail.ID).Count() == 0 && orderDetail.Quantity == orderDetail.BackQuantity)
            {
                //表示含有退运费
                return order.PostFee;
            }
            return 0;
        }

        /// <summary>
        /// 实时获取退款金额
        /// </summary>
        /// <param name="uID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetReturnPriceDto> GetReturnPrice(long uID, GetReturnPriceRequest request)
        {
            ResponseModel<GetReturnPriceDto> result = new ResponseModel<GetReturnPriceDto>();

            Order order = null;
            OrderDetail orderDetail = null;
            List<ReturnOrder> returnOrderList = new List<ReturnOrder>();

            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(request.OrderID);
                orderDetail = work.OrderDetailRep.Get(request.OrderDetailID);
                returnOrderList = ReturnOrderBusiness.GetInstance.GetListByOrderIds(new List<long>() { request.OrderID });
            }

            if (order == null || order.ID == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取失败，请刷新页面或联系系统管理员";
                //解除并发锁
                return result;
            }
            if (orderDetail == null || orderDetail.ID == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                //解除并发锁
                return result;
            }
            if (orderDetail.BackQuantity + request.BackQty > orderDetail.Quantity)
            {
                request.BackQty = orderDetail.Quantity - orderDetail.BackQuantity;
                if (order.DeliverType == DeliverType.Coupon)
                {
                    var validBuis = OrderCouponBusiness.GetInstance.GetCanFreezeBusinessIds(order.MallID, order.UID, orderDetail.ID);
                    if (validBuis.Code != CodeEnum.Success)
                    {

                        result.Code = CodeEnum.Error;
                        result.Data = new GetReturnPriceDto(0, 0, 0);
                        result.Message = "获取券状态失败，请稍后再试";
                        return result;
                    }
                    var canReturnCount = validBuis.Data.Count;
                    if (canReturnCount == 0)
                    {
                        result.Data = new GetReturnPriceDto(0, 0, 0);
                        return result;
                    }
                    if (request.BackQty > canReturnCount)
                    {
                        request.BackQty = canReturnCount;
                    }
                }
            }


            var res = ReturnOrderBusiness.GetInstance.GetBackPrice(orderDetail, request.BackQty, false);
            result.Data = new GetReturnPriceDto(Convert.ToDecimal(res.Item1), Convert.ToDecimal(res.Item3), request.BackQty);
            return result;
        }
    }
}
