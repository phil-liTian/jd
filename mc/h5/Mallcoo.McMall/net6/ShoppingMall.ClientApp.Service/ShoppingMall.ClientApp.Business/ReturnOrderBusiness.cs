using Mc.Mall.Enum;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using ShoppingMall.ClientApp.Repository.Mongo.Task;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.Entity.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using MongoDB.Driver;
using ShoppingMall.Enum.Custom;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Web.Util;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.Web.Util.Custom;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Service;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Response;
using ShoppingMall.ThirdParty.Service.Impl.OP.Service;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using ShoppingMall.ClientApp.BusinessModel.Tiktok;
using Newtonsoft.Json;
using MallCoo.Framework.MongoDB;
using Jd.Api.Request;
using ShoppingMall.ThirdParty.Service.Impl.Alarm;

namespace ShoppingMall.ClientApp.Business
{
    public class ReturnOrderBusiness
    {
        #region GetInstance

        private static Lazy<ReturnOrderBusiness> _instance = new Lazy<ReturnOrderBusiness>(() => new ReturnOrderBusiness());
        public static ReturnOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Repository

        /// <summary>
        /// 物流公司
        /// </summary>
        ExpressCompanyRepository expressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        /// <summary>
        /// 重复提交跟踪表
        /// </summary>
        TransactionRepository TransactionRep
        {
            get { return RepositoryContainer.Resolve<TransactionRepository>(); }
        }

        /// <summary>
        /// 商场基础信息配置表
        /// </summary>
        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        /// <summary>
        /// 商户的短信提醒配置表
        /// </summary>
        ShopMessageConfigRepository shopMessageConfigRep
        {
            get
            {
                return RepositoryContainer.Resolve<ShopMessageConfigRepository>();
            }
        }
        /// <summary>
        /// 订单redis仓储
        /// </summary>
        OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();
        /// <summary>
        /// 第三方订单关联关系
        /// </summary>
        private OrderSkuMappingRepository OrderSkuMappingRep
        {
            get
            {
                return RepositoryContainer.Resolve<OrderSkuMappingRepository>();
            }
        }
        /// <summary>
        /// 第三方自主下单任务 仓储
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();
            }
        }

        /// <summary>
        /// 获取JD售后单服务号任务
        /// </summary>
        private JDGetServiceIDTaskRepository JDGetServiceIDTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<JDGetServiceIDTaskRepository>();
            }
        }

        /// <summary>
        /// 优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep
        {
            get
            {
                return RepositoryContainer.Resolve<OrderPromotionDetailRepository>();
            }
        }

        /// <summary>
        /// 第三方退款单关联关系表
        /// </summary>
        Refund3TPMappingRepository refund3TPMappingRep
        {
            get
            {
                return RepositoryContainer.Resolve<Refund3TPMappingRepository>();
            }
        }

        /// <summary>
        /// 订单自提明细
        /// </summary>
        OrderDetailPickUpRepository orderPickUpDetailRep
        {
            get
            {
                return RepositoryContainer.Resolve<OrderDetailPickUpRepository>();
            }
        }

        /// <summary>
        /// 售后单自动驳回任务
        /// </summary>
        RefundAutoRejectTaskRepository refundAutoRejectTaskRepository => RepositoryContainer.Resolve<RefundAutoRejectTaskRepository>();

        MsgAuthApplyRecordRepository msgAuthApplyRecordRep => RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();


        OrderRefundTaskRepository orderRefundTaskRep => RepositoryContainer.Resolve<OrderRefundTaskRepository>();


        private TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();
        private GroupOrderRepository groupOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();
        private GroupJoinRepository groupJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();

        private OrderOnlineDeliveryRepository orderOnlineDeliveryRepo => RepositoryContainer.Resolve<OrderOnlineDeliveryRepository>();

        private ExpressRepository expressRep => RepositoryContainer.Resolve<ExpressRepository>();
        private CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();
        #endregion

        /// <summary>
        /// 是否支持单个退款
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public bool CanSingleRefund(OrderDetail orderDetail)
        {
            bool canSingleRefund = true;

            var orderPromotionDetail = OrderBusiness.GetInstance.GetOrderPromotionDetail(orderDetail, OrderPromotionDetailType.Order);

            if (orderPromotionDetail != null && orderPromotionDetail.PromotionItems != null)
            {
                var scAmountTotal = orderPromotionDetail.PromotionItems.Sum(x => x.SCAmount);
                var skuUnitPrice = Math.Floor(orderDetail.SubTotalPrice * 100 / orderDetail.Quantity) / 100;

                ///当补差金额大于0，但是sku 单个售价小于0.01时，仅支持整单退款
                if (scAmountTotal > 0 && skuUnitPrice < (decimal)0.01)
                {
                    canSingleRefund = false;
                }
            }

            return canSingleRefund;
        }



        /// <summary>
        /// 根据订单Id集合获取对应的退单集合
        /// </summary>
        /// <param name="orderIds">订单Id集合</param>
        /// <returns></returns>
        public List<ReturnOrder> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ReturnOrderRep.GetListByOrderIds(orderIds).ToList();
            }
        }

        /// <summary>
        /// 根据订单Id获取其对应的最新一条退款申请信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ReturnOrder GetByOrderId(long mallID, long uid, long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ReturnOrderRep.GetByOrderId(mallID, uid, orderId);
            }
        }

        /// <summary>
        /// 根据订单明细Id获取其对应的最新一条退款申请信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ReturnOrder GetByOrderDetailId(long mallID, long uid, long returnOrderDetailId, long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                if (returnOrderDetailId > 0)
                {
                    return work.ReturnOrderRep.GetByOrderDetailId(mallID, uid, returnOrderDetailId);
                }
                else
                {
                    return work.ReturnOrderRep.GetByOrderId(mallID, uid, orderId);
                }
            }
        }

        #region 申请退单（对已支付订单，根据订单（各商家订单），做退单）
        /// <summary>
        /// 申请退单（对已支付订单，根据订单（各商家订单），做退单）
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="uName">用户名</param>
        /// <param name="mallId">商场Id</param>
        ///<param name="orderId">订单Id</param>
        ///<param name="returnNote">退货说明</param>
        ///<param name="returnReason">退款原因</param>
        /// <returns></returns>
        /// <returns></returns>
        public async Task<Result<ApplyReturnOrderBModel>> ApplyReturnOrder(long uid, string uName, long mallId, long orderId, long orderDetailId, int backQuantity, string returnNote, string returnReason, int returnReasonId = 0, string msgAuthApplyId = "")
        {
            Result<ApplyReturnOrderBModel> result = new Result<ApplyReturnOrderBModel>();
            result.Data = new ApplyReturnOrderBModel();
            bool locked = OrderRep_Redis.LockeTake_ApplyReturnOrder(uid);
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "已申请退款，请勿重复操作";
                return result;
            }

            Order order = null;
            OrderDetail orderDetail = null;
            List<ReturnOrder> returnOrderList = new List<ReturnOrder>();

            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(orderId);
                orderDetail = work.OrderDetailRep.Get(orderDetailId);
                returnOrderList = ReturnOrderBusiness.GetInstance.GetListByOrderIds(new List<long>() { orderId });
            }


            #region 获取当前商场的基础配置
            MallConfig mallConfig = GetMallConfig(mallId);
            #endregion

            var disOrderDetail = DistributionBusiness.GetInstance.GetDisOrderDetailByOrderDetailId(orderDetailId);

            #region 基础数据验证
            if (order == null || order.ID == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            if (order.DataSource == DataSource.TiktokApplet)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单仅支持抖音小程序售后";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            //备货后判断是否允许退款
            if (order.DeliverType == DeliverType.StorePickup && order.IsOpenStockUp && order.OrderStatus == OrderStatus.Accepted && !order.IsOpenRefund)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商家已经备货，暂不支持退款，可与商家进一步沟通";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            ///只判断成功交易的情况
            if (order.OrderStatus == OrderStatus.Accomplished)
            {
                if (order.DeliverType == DeliverType.StorePickup && mallConfig.IsAllowOfflineReturn.Value == false)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "抱歉，已经提货的订单不允许申请退款";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }

                if (order.DeliverType == DeliverType.Coupon && order.ReceiptTime.HasValue)
                {
                    if (disOrderDetail != null)
                    {
                        // 经过分销推广购买的猫酷券商品，维权有效期为15天
                        if (order.ReceiptTime.Value.AddDays(15) < DateTime.Now)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = "抱歉，售后保障期已过，您可与商家进一步沟通，感谢理解。";
                            //解除并发锁
                            OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                            return result;
                        }
                    }
                    //不是经过分销推广购买的猫酷券商品，维权有效期为1年
                    if (order.ReceiptTime.Value.AddYears(1) < DateTime.Now)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "抱歉，售后保障期已过，您可与商家进一步沟通。";
                        //解除并发锁
                        OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                        return result;
                    }
                }
                else
                {
                    if (order.ReceiptTime.HasValue && order.ReceiptTime.Value.AddDays(15) < DateTime.Now)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "抱歉，售后保障期已过，您可与商家进一步沟通。";
                        //解除并发锁
                        OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                        return result;
                    }
                }

            }

            //判断当前OrderDetail是否可以提交申请
            var returnOrderS = new ReturnOrder();
            //退款失败 还可以重试退款 同个sku不可以退多次
            var validReturnOrders = returnOrderList.Where(x => x.OrderDetailID == orderDetail.ID
                                                      && x.ReturnOrderStatus != ReturnOrderStatus.Canceled
                                                      && x.ReturnOrderStatus != ReturnOrderStatus.Reject).OrderByDescending(x => x.ID).ToList();
            if (order.OrderStatus == OrderStatus.Payed || order.OrderStatus == OrderStatus.Accepted || order.OrderStatus == OrderStatus.Send)
            {
                // 未受理前,仅判断未受理前的退款单的状态
                returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnAmount).OrderByDescending(x => x.ID).FirstOrDefault();
            }
            else
            {
                //确认收货后，需过滤掉未受理前的退款单状态，仅参考确认收货后的退款单
                returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnProduct).OrderByDescending(x => x.ID).FirstOrDefault();
            }

            if (returnOrderS != null && returnOrderS.ID > 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "不能重复提交退款申请";
                result.Data.ReturnOrder = returnOrderS;
                result.Data.OrderDetail = orderDetail;
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            //自提订单 备货后也支持申请退款
            if (order.OrderStatus != OrderStatus.Payed && order.OrderStatus != OrderStatus.Accomplished && order.OrderStatus != OrderStatus.Accepted && !(order.DeliverType == DeliverType.StorePickup && order.OrderStatus == OrderStatus.Accepted))
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前订单状态无法申请退款，请刷新页面或联系系统管理员";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            if (order.DeliverType == DeliverType.Logistics && order.OrderStatus == OrderStatus.Accepted && order.DeliveryMethod == DeliveryMethodEnum.Normal)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商家已受理订单，如需退款请联系客服";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            //获取商户名称
            var shop = ShopBusiness.GetInstance.Get(order.ShopID);

            if (orderDetail == null || orderDetail.ID == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            if (orderDetail.BackQuantity + backQuantity > orderDetail.Quantity)
            {
                result.Code = CodeEnum.Error;
                result.Message = "退款商品数量不足";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            //虚拟商品 不能申请售后
            if (orderDetail.ProductPrepaidType == ProductPrepaidType.Virtual && orderDetail.ProductPlatform == ProductPlatformEnum.AllinPay && order.OrderStatus != OrderStatus.Payed)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前商品不支持主动退款或售后";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            //虚拟商品 不能申请售后
            if (orderDetail.ProductPrepaidType == ProductPrepaidType.Virtual && orderDetail.ProductPlatform == ProductPlatformEnum.Fulu)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前商品不支持主动退款或售后";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }


            var canRefundSingle = CanSingleRefund(orderDetail);
            if (canRefundSingle == false && backQuantity < (orderDetail.Quantity - orderDetail.BackQuantity))
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前商品不支持拆分退款";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            //若为定制单需判断是否可以售后
            Result<CustomOrder> checkCOrder = CheckCustomOrder(order, orderDetail, backQuantity);
            if (checkCOrder.Code != CodeEnum.Success)
            {
                result.Code = checkCOrder.Code;
                result.Message = checkCOrder.Message;
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            //定制单退款直接走定制单逻辑
            if (CustomHelper.IsCustomOrder(order.OrderType))
            {
                return CustomOrderBusiness.GetInstance.ApplyReturnOrder(mallConfig, checkCOrder.Data, uid, uName, mallId, orderId, orderDetailId, backQuantity, returnNote, returnReason
                    , order, orderDetail, shop, msgAuthApplyId);
            }

            #region 拼团订单
            var res = GroupBusiness.GetInstance.CheckGroupOrder(order);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            #endregion

            #region 自提订单 交易完成之前 需要验证退款数量不能超过未核销数量
            res = CheckBackQuantity(order, orderDetail, backQuantity);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }
            #endregion

            #endregion

            OrderSkuMapping skuMapping = new OrderSkuMapping();
            #region 京东订单是否可售后验证
            if (order.ProductSource3TP == ProductSource3TP.JD)
            {
                skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == orderId && x.OrderDetailID == orderDetailId && x.ProductSource3TP == ProductSource3TP.JD);

                if (skuMapping == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前订单不支持售后，请刷新页面或联系系统管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }

                //JD订单，仅支持全额退款，不支持部分退款
                backQuantity = orderDetail.Quantity;
            }

            #endregion

            #region 京东开普勒订单验证是否可售后

            if (order.ProductSource3TP == ProductSource3TP.JDCPT)
            {
                skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == orderId && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDCPT);

                var canApply = JDCPTBusiness.GetInstance.CanRefund(orderDetail, skuMapping);
                if (canApply.Code != CodeEnum.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前CPT订单不支持售后，请刷新页面或联系系统管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
                if (canApply.Data + backQuantity > orderDetail.Quantity)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前CPT订单最大可申请退款数量：" + (orderDetail.Quantity - orderDetail.BackQuantity);
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }

                //兼容小程序老版本无returnReasonId输入的情况
                if (returnReasonId == 0)
                {
                    var getApplyReasonList = JDCPTBusiness.GetInstance.GetApplyReason(orderDetail, skuMapping, order.ProductSource3TP);

                    if (getApplyReasonList.Count > 0)
                    {
                        returnReasonId = getApplyReasonList.FirstOrDefault().ApplyReasonId;
                        returnReason = getApplyReasonList.FirstOrDefault().ApplyReasonName;
                    }
                }
            }

            #endregion

            #region 京东全球购订单是否可售后验证
            if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                Result canRefund = JDWorldwideBusiness.GetInstance.CanRefund(order);
                if (canRefund.Code != CodeEnum.Success)
                {
                    result.Code = canRefund.Code;
                    result.Message = canRefund.Message;
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }

            #endregion

            #region 京东VOP订单验证是否可售后

            if (order.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == orderId && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDVOP);

                var canApply = JDVOPBusiness.GetInstance.CanRefund(orderDetail, skuMapping);
                if (canApply.Code != CodeEnum.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前vop订单不支持售后，请刷新页面或联系系统管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
                if (canApply.Data < backQuantity)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前VOP订单最大可申请退款数量：" + canApply.Data;
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }

            #endregion

            #region 京东国际（海库）订单验证是否可售后
            if (order.ProductSource3TP == ProductSource3TP.JDInternational)
            {
                //不支持部分退，因为没有售后退款逻辑，如果买3个商品，支付2小时内退2个，剩下1个清关失败，就导致永远都没法退款了，所以就只支持全退
                if (backQuantity < orderDetail.Quantity)
                {
                    result.Code = Code.CodeEnum.Error;
                    result.Message = "海库订单不支持部分退款";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }

                Result canRefund = JDHKBusiness.GetInstance.CanRefund(order.PayTime, order.ThirdPartyOrderStatus);
                if (canRefund.Code != CodeEnum.Success)
                {
                    result.Code = canRefund.Code;
                    result.Message = canRefund.Message;
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }
            #endregion

            #region 享库存 验证券码是否可以退
            Result<List<string>> xkcunResult = new Result<List<string>>();
            //订单必须时交易成功后才走享库存接口
            if (order.ProductSource3TP == ProductSource3TP.XKCUN && order.OrderStatus == OrderStatus.Accomplished)
            {
                skuMapping = OrderSkuMappingBusiness.GetInstance.GetByOrderDetailId(order.ID, orderDetail.ID, ProductSource3TP.XKCUN);
                xkcunResult = await CheckXKCUNBackQuantity(order, orderDetail, backQuantity, skuMapping);
                if (xkcunResult.Code != CodeEnum.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = xkcunResult.Message;
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }
            #endregion

            #region 电子券订单可售后验证和冻结
            var freezedBusIds = new List<string>();//已冻结的猫酷券，用于申请退款失败后的解冻回滚
            if (orderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                var validBuis = OrderCouponBusiness.GetInstance.GetCanFreezeBusinessIds(order.MallID, order.UID, orderDetail.ID);
                if (validBuis.Code == CodeEnum.Success && validBuis.Data.Count > 0)
                {
                    var canReturnCount = validBuis.Data.Count;

                    if (canReturnCount < backQuantity)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "当前退款数量超出实际可退款数量，最大可退款数量" + canReturnCount;
                        //解除并发锁
                        OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                        return result;
                    }

                    #region 冻结退款部分的券

                    var freezeRes = OrderCouponBusiness.GetInstance.FreezeCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, validBuis.Data, backQuantity);

                    if (freezeRes.Code == CodeEnum.Success)
                    {
                        freezedBusIds = freezeRes.Data;
                        if (freezedBusIds.Count < backQuantity)
                        {
                            //冻结数量不对，需要解冻已经冻结的券
                            var thawRes = OrderCouponBusiness.GetInstance.ThawCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, freezedBusIds);

                            result.Code = CodeEnum.Error;
                            result.Message = "部分券冻结失败，请刷新页面或联系系统管理员";
                            //解除并发锁
                            OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "当前电子券订单不支持售后，请刷新页面或联系系统管理员";
                        //解除并发锁
                        OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                        return result;
                    }

                    #endregion

                }
                else
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前电子券订单不支持售后，请刷新页面或联系系统管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }

            #endregion

            #region 获取当前商户的短信提醒配置
            var shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(mallId, order.ShopID);

            #endregion


            //线上发货 需先取消发货单
            Result cancelRes = await CancelDeliveryOrder(order, uid, uName);
            if (cancelRes.Code != CodeEnum.Success)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "商家已受理订单，如需退款请联系客服处理";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            #region 生成退款单数据

            var initSaleRes = true;
            List<ReturnOrder> returnOrders = new List<ReturnOrder>();
            var resRO = initReturnOrders(order, orderDetail, mallConfig, mallId, backQuantity, uid, uName, shop, returnNote, returnReason);

            if (resRO.Code != CodeEnum.Success)
            {
                initSaleRes = false;
            }
            returnOrders.Add(resRO.Data);

            #region 如果存在退款单生成失败时，需要将returnOrders已经生成的退款单回滚掉

            if (initSaleRes == false)
            {
                foreach (var ro in returnOrders)
                {
                    CancelReturnOrder(uid, uName, mallId, ro.ID, false);
                }

                result.Code = Code.CodeEnum.Error;
                result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            #endregion

            #region 用户退单提醒任务 -通知商户

            if (initSaleRes && returnOrders.Count > 0)
            {
                if (shopMessageConfig != null && shopMessageConfig.IsReturnRemind)
                {
                    ShopMessageSendTaskBusiness.GetInstance.Add(new Entity.ShopMessage.ShopMessageSendTask
                    {
                        MallID = order.MallID,
                        ShopID = order.ShopID,
                        OrderId = order.ID,
                        ReturnOrderId = returnOrders.FirstOrDefault().ID,//只需要提醒一次即可
                        MessageType = Entity.ShopMessage.MessageType.ReturnOrder
                    });
                }
                //退款申请的短信通知
                SendByReturn(mallId, uid, mallConfig.OrderReturnPhone, order.Receiver, order.OrderNo, mallConfig.OrderReturnSmsTemplate);
            }
            #endregion

            #endregion

            #region 京东订单，申请售后
            var isJDSaleSucess = true;
            var logMessage = "";
            if (order.ProductSource3TP == ProductSource3TP.JD)
            {
                #region 京东地址转换

                GetJDAddressFromAddressRequest getJDAddressFromAddressRequest = new GetJDAddressFromAddressRequest(order.UID)
                {
                    address = order.Address()
                };

                var JDRegionMap = JDOrderService.GetInstance.InvokeJDAPI<GetJDAddressFromAddressResponse>(getJDAddressFromAddressRequest, JDUrlConfig.GetJDAddressFromAddress);

                #endregion

                #region 京东订单，发起售后
                SaleApplyRequest saleApplyRequest = new SaleApplyRequest(order.UID)
                {
                    addressDto = new Address()
                    {
                        name = string.IsNullOrEmpty(order.Receiver) == false ? order.Receiver : orderDetail.UserName,
                        mobile = string.IsNullOrEmpty(order.ReceiverPhone) == false ? order.ReceiverPhone : order.Mobile,
                        provinceId = JDRegionMap.value.provinceId,
                        cityId = JDRegionMap.value.cityId,
                        countyId = JDRegionMap.value.countyId,
                        townId = JDRegionMap.value.townId,
                        addressDetail = order.Address()
                    },
                    orderNo = skuMapping.ThirdPartyOrderNo,
                    skuNum = backQuantity,
                    questionDesc = returnReason
                };

                DateTime applyTime = DateTime.Now;
                var saleApplyRes = JDOrderService.GetInstance.InvokeJDAPI<SaleApplyResponse>(saleApplyRequest, JDUrlConfig.SaleApply);

                #endregion

                if (saleApplyRes.success)
                {
                    #region 生成一条刷新获取服务单ID的任务
                    //List<JDSaleItem> jdsaleItems = new List<JDSaleItem>();
                    //foreach (var rOrder in returnOrders)
                    //{
                    //    jdsaleItems.Add(new JDSaleItem()
                    //    {
                    //        ReturnOrderID=rOrder.ID,
                    //        ReturnOrderDetailID=rOrder.ReturnOrderDetailID
                    //    });
                    //}

                    var JDGetServiceIDTask = new JDGetServiceIDTask()
                    {
                        ThirdPartyOrderNo = skuMapping.ThirdPartyOrderNo,
                        ThirdPartySkuID = skuMapping.ThirdPartySkuID.ToString(),
                        UID = order.UID,
                        OrderID = order.ID,
                        OrderDetailID = orderDetail.ID,
                        ReturnOrderID = returnOrders.FirstOrDefault().ID,
                        ReturnOrderDetailID = returnOrders.FirstOrDefault().ReturnOrderDetailID,
                        ApplyTime = applyTime
                    };
                    JDGetServiceIDTaskRep.Insert(JDGetServiceIDTask);

                    #endregion
                }
                else
                {
                    isJDSaleSucess = false;
                    logMessage = "第三方售后申请失败，原因：" + saleApplyRes.resultMsg;
                }

                #region 记录订单变更日志

                OrderBusiness.GetInstance.AddOneOrderHistory(orderId, uid, uName, isJDSaleSucess ? "创建京东退款单成功" + logMessage : "创建京东退款单失败," + logMessage, OrderOperateType.Refund_Create_3tp);

                #endregion
            }

            #endregion

            #region 失败后，自动取消退款单

            if (isJDSaleSucess == false)
            {
                foreach (var rOrder in returnOrders)
                {
                    CancelReturnOrder(uid, uName, mallId, rOrder.ID, false);
                }

                result.Code = CodeEnum.Error;
                result.Message = "申请退款失败，售后单将自动回滚，请重新操作或咨询管理员";
                //解除并发锁
                OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                return result;
            }

            #endregion

            #region 开普乐订单，申请售后
            if (order.ProductSource3TP == ProductSource3TP.JDCPT)
            {
                #region 发起开普勒售后申请
                var createApplyRes = JDCPTBusiness.GetInstance.CreateAfsApply(orderDetail, skuMapping, backQuantity, returnReason, returnReasonId, returnOrders.FirstOrDefault().ID.ToString());

                if (createApplyRes.code == "0" && createApplyRes.result.success)
                {
                    #region 生成多条Refund3TPMapping数据，数量为backQuantity

                    List<Refund3TPMapping> refund3TPMappingList = new List<Refund3TPMapping>();
                    for (int i = 0; i < backQuantity; i++)
                    {
                        refund3TPMappingList.Add(new Refund3TPMapping()
                        {
                            ThirdPartyOrderNo = skuMapping.ThirdPartyOrderNo,
                            ThirdPartySkuID = skuMapping.ThirdPartySkuID,
                            OrderID = order.ID,
                            OrderDetailID = orderDetail.ID,
                            ReturnOrderID = returnOrders.FirstOrDefault().ID,
                            ReturnOrderDetailID = returnOrders.FirstOrDefault().ReturnOrderDetailID,
                            ApplyID = createApplyRes.result.data.afsApplyId.ToString(),
                            ServiceID = "",//由售后单申请成功MQ回写
                            productSource3TP = ProductSource3TP.JDCPT,
                            ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.None
                        });
                    }
                    refund3TPMappingRep.InsertBatch(refund3TPMappingList);

                    #endregion
                }

                #endregion

                else
                {
                    foreach (var rOrder in returnOrders)
                    {
                        CancelReturnOrder(uid, uName, mallId, rOrder.ID, false);
                    }
                    result.Code = CodeEnum.Error;
                    result.Message = "申请退款失败，售后单将自动回滚，请重新操作或咨询管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }

            #endregion

            #region 京东全球购订单 申请退款
            if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                //发起京东全球购取消订单申请（异步接收订单取消结果）
                var cancelOrderRequest = JDWorldwideBusiness.GetInstance.CancelOrder(mallId, skuMapping, returnReasonId);
                if (cancelOrderRequest.code == "0" && cancelOrderRequest.result.success)
                {
                    //京东全球购的自动退款（任务去走自动退款流程）
                    AutoRefundPay(resRO.Data);
                }
                else
                {
                    foreach (var rOrder in returnOrders)
                    {
                        CancelReturnOrder(uid, uName, mallId, rOrder.ID, false);
                    }
                    result.Code = CodeEnum.Error;
                    result.Message = "申请退款失败，退款单单将自动回滚，请重新操作或咨询管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }
            #endregion

            #region VOP订单，申请售后
            if (order.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                #region 发起VOP售后申请

                var createApplyRes = VopAfsCreateAfsApply(order, orderDetail, skuMapping, backQuantity, returnOrders.FirstOrDefault().ID.ToString(), returnReason);

                if (!createApplyRes.Success)
                {
                    foreach (var rOrder in returnOrders)
                    {
                        CancelReturnOrder(uid, uName, mallId, rOrder.ID, false);
                    }
                    result.Code = CodeEnum.Error;
                    result.Message = "申请退款失败，售后单将自动回滚，请重新操作或咨询管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
                #endregion
            }

            #endregion

            #region 京东国际订单 申请售后
            if (order.ProductSource3TP == ProductSource3TP.JDInternational)
            {
                //是否需要去取消发货单
                if (HK_NeedCancelOrder(order))
                {
                    //取消海库发货单，取消成功后才能做退款
                    var hkCancelOrderResult = await HK_CancelOrder(uid, mallId, returnReason, result, order, orderDetail);
                    if (hkCancelOrderResult.Code != CodeEnum.Success)
                    {
                        CancelReturnOrder(uid, uName, mallId, returnOrders.FirstOrDefault().ID, false);
                        return hkCancelOrderResult;
                    }
                }

                //京东国际的自动退款（任务去走自动退款流程）
                AutoRefundPay(resRO.Data);
            }
            #endregion

            #region 享库存订单，申请售后
            //只有交易成功时才走享库存接口
            if (order.ProductSource3TP == ProductSource3TP.XKCUN && order.OrderStatus == OrderStatus.Accomplished)
            {
                Result<string> xkcunRefunResult = await XKCUNRefund(order, orderDetail, skuMapping, backQuantity, returnReason, returnOrders.FirstOrDefault(), xkcunResult.Data);
                if (xkcunRefunResult.Code != CodeEnum.Success)
                {
                    CancelReturnOrder(uid, uName, mallId, returnOrders.FirstOrDefault().ID, false);
                    result.Code = CodeEnum.Error;
                    result.Message = "申请退款失败，售后单将自动回滚，请重新操作或咨询管理员";
                    //解除并发锁
                    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
                    return result;
                }
            }
            #endregion

            //西瓜作废
            //Result xgCouponRes = await XGCouponCancel(order, orderDetail, freezedBusIds);
            //if (xgCouponRes.Code != CodeEnum.Success)
            //{
            //    CancelReturnOrder(uid, uName, mallId, returnOrders.FirstOrDefault().ID, false);
            //    result.Code = CodeEnum.Error;
            //    result.Message = "申请退款失败，售后单将自动回滚，请重新操作或咨询管理员";
            //    //解除并发锁
            //    OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
            //    return result;
            //}
            #region 自提订单 sku情况需要修改商品的自提状态
            if (order.DeliverType == DeliverType.StorePickup)
            {
                UpdateOrderPickUpDetailStatus(order, orderDetail);
            }
            #endregion


            result.Data.ReturnOrder = returnOrders.FirstOrDefault();
            result.Data.OrderDetail = orderDetail;
            #region 商户微信模板消息推送
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mallId, order.ShopID);
            if (shopBaseConfig != null && shopBaseConfig.IsOpenMgMessage)
            {
                MPMessageTaskBusiness.GetInstance.SetMPMessageTaskForReturn(result.Data.ReturnOrder, orderDetail);
            }
            #endregion

            //result.Data.TiktokApplyRefundParam = GetTTApplyRefundParam(order, returnOrders.FirstOrDefault(), resRO.Data2, freezedBusIds);

            //解除并发锁
            OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);

            foreach (var item in returnOrders)
            {
                //添加订阅消息授权记录
                msgAuthApplyRecordRep.InsertRecord(mallId, uid, item.ID, Enum.SubscribeMsgNodeType.Apply_Refund, msgAuthApplyId);

            }
            //添加告警中心
            AddAlarmCenter(order);
            return result;
        }

        /// <summary>
        /// 告警中心
        /// </summary>
        /// <param name="order"></param>
        private void AddAlarmCenter(Order order)
        {
            //公共库 京东vop 与京东 开普勒
            if (order.ProductSource3TP != ProductSource3TP.JDVOP && order.ProductSource3TP != ProductSource3TP.JDCPT && order.ShopID != RepositoryConfig.VirtulShopID)
            {
                return;
            }
            var request = new ThirdParty.Service.Impl.Alarm.Request.AlarmSendRequest();
            request.AlarmId = BusinessWebConfig.MallRefund_AlarmId;
            request.Body = $"有人发起退单了，订单号：{order.OrderNo}";
            request.Level = 2;
            request.Title = $"【{(order.ProductSource3TP == ProductSource3TP.JDCPT ? "京东开普勒" : "京东VOP")}】";
            try
            {
                AlarmCenterClient.GetInstance.Send(request);
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 获取抖音小程序申请退款参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
        /// <param name="data2"></param>
        /// <param name="freezedBusIds"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private string GetTTApplyRefundParam(Order order, ReturnOrder returnOrder, OrderDetail returnOrderDetail, List<string> freezedBusIds)
        {
            if (order.DataSource != DataSource.TiktokApplet)
            {
                return "";
            }
            var param = new TiktokApplyRefundModel();
            param.callbackData.refund_no = returnOrder.RefundNo;
            param.refundInfo.reason = new List<string> { returnOrder.ReturnReason };
            param.refundInfo.note = returnOrder.ReturnNote ?? "";
            param.outOrderNo = returnOrder.RefundNo;
            var price = returnOrder.ReturnAmount * 100 / returnOrderDetail.BackQuantity;
            var codeDetails = couponOrderDetailRep.GetList(x => x.OrderDetailID == returnOrderDetail.SourceOrderDetailID && freezedBusIds.Contains(x.BusinessID));
            for (int i = 0; i < returnOrderDetail.BackQuantity; i++)
            {
                var itemId = codeDetails[i]?.ThirdItemOrderID ?? "";
                param.itemOrderList.Add(new ItemOrderList
                {
                    itemOrderId = itemId,
                    refundAmount = long.Parse(price.ToString())
                });
            }

            return JsonConvert.SerializeObject(param);
        }

        /// <summary>
        /// 西瓜券作废
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="freezedBusIds"></param>
        /// <returns></returns>
        private async Task<Result> XGCouponCancel(Order order, OrderDetail orderDetail, List<string> freezedBusIds)
        {
            if (orderDetail.ProductPrepaidType != ProductPrepaidType.Coupon || orderDetail.ProductPlatform != ProductPlatformEnum.XGCoupon)
            {
                return new Result();
            }
            List<CouponOrderDetail> couponOrderDetails = OrderCouponBusiness.GetInstance.GetByBusIds(orderDetail.ID, freezedBusIds);

            var config = XGCouponConfigBusiness.GetInstance.GetConfigByMid(order.MallID);
            if (config == null)
            {
                return new Result
                {
                    Code = CodeEnum.Error,
                    Message = "无相关配置"
                };
            }
            foreach (var item in couponOrderDetails)
            {
                //获取西瓜券的券码
                string vcode = McCouponUtil.GetThirdVCode(item.VCode);
                var request = new ThirdParty.Service.Impl.XGCoupon.Request.CouponCancelRequest
                {
                    code = vcode,
                    postRefId = orderDetail.ProductSpecCode
                };
                var res = await XGCouponCancelService.GetInstance.Execute(request, config, item.VCode);

                if (!res.isSuccess())
                {
                    return new Result
                    {
                        Code = CodeEnum.Error,
                        Message = "券作废失败"
                    };
                }
            }

            return new Result();
        }

        /// <summary>
        /// 取消线上物流订单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task<Result> CancelDeliveryOrder(Order order, long uid, string uName)
        {
            var result = new Result();
            if (order.DeliveryMethod != DeliveryMethodEnum.Online_WxMini || order.OrderStatus == OrderStatus.Accomplished || order.OrderStatus == OrderStatus.Payed)
            {
                return result;
            }
            var orderDelivery = orderOnlineDeliveryRepo.GetOne(order.ID);
            if (orderDelivery == null)
            {
                result.Code = CodeEnum.Error;
                return result;
            }
            if (orderDelivery.DeliveryStatus != OnlineDeliveryStatus.Pending)
            {
                result.Code = CodeEnum.Error;
                return result;
            }
            var res = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = orderDelivery.WxMiniAppID }, orderDelivery.MallID, orderDelivery.WxMiniAppID);
            if (res.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取token失败";
                return result;
            }
            var cancelRes = await ThirdParty.Service.Impl.WxMini.Service.ExpressOrderCancelService.GetInstance.Execute(new ThirdParty.Service.Impl.WxMini.Request.ExpressOrderCancelRequest
            {
                delivery_id = orderDelivery.DeliveryID,
                order_id = orderDelivery.DeliveryOrderID,
                waybill_id = orderDelivery.WaybillID
            }, orderDelivery.MallID, res.Data, order.ID.ToString());

            if (!cancelRes.IsSuccess())
            {
                result.Code = CodeEnum.Error;
                result.Message = "取消失败";
                return result;
            }
            expressRep.DeleteMany(x => x.OrderID == order.ID && x.ExpressNumber == orderDelivery.WaybillID && x.SourceType == Enum.Express.SourceType.Shopping);
            orderOnlineDeliveryRepo.UpdateOne(x => x.ID == orderDelivery.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
              .Set(t => t.Updator, uName)
              .Set(t => t.UpdatorID, uid)
              .Set(t => t.DeliveryStatus, OnlineDeliveryStatus.HandCancel));
            return result;
        }

        /// <summary>
        /// 海库订单是否需要去取消发货单
        /// 获取置顶商场的基础配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private MallConfig GetMallConfig(long mallId)
        {
            MallConfig mallConfig = MallConfigRep.GetByMallID(mallId);
            if (mallConfig == null)
            {
                //若该商场没有配置过MallConfig，则给一个有默认值的实体
                mallConfig = new MallConfig()
                {
                    IsAllowOfflineReturn = false
                };
            }
            if (!mallConfig.IsAllowOfflineReturn.HasValue)
            {
                mallConfig.IsAllowOfflineReturn = false;
            }

            return mallConfig;
        }

        /// <summary>
        /// 自动退款
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool HK_NeedCancelOrder(Order order)
        {
            //如果不处于待清关，则表示已经创建过发货单了，需要去主动取消发货单
            if (order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.UnCreated)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 调用海库发货单取消
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="returnReason"></param>
        /// <param name="result"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        private async Task<Result<ApplyReturnOrderBModel>> HK_CancelOrder(long uid, long mallId, string returnReason, Result<ApplyReturnOrderBModel> result, Order order, OrderDetail orderDetail)
        {
            Product product;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(orderDetail.ProductID);
            }
            //TradeRebate tradeRebate = tradeRebateRep.GetListByOrderTradeID(order.OrderTradeID).FirstOrDefault();

            var hkCancelRequest = new ThirdParty.Service.Impl.HKECM.Request.HKECMOrderCancelRequest()
            {
                WarehouseCode = product.WarehouseCode,
                OrderCode = order.OrderNo,
                OrderType = "JYCK",
                CancelReason = returnReason
            };
            try
            {
                HKECMOrderCancelResponse hkCancelResponse = await HKECMOrderCancelService.GetInstance.Execute(hkCancelRequest, mallId, order.ID + "").ConfigureAwait(false);
                if (!hkCancelResponse.IsSuccess)
                {
                    return HkCancelFailResult(uid, result);
                }
            }
            catch (Exception ex)
            {
                return HkCancelFailResult(uid, result);
            }

            return result;
        }


        private Result<ApplyReturnOrderBModel> HkCancelFailResult(long uid, Result<ApplyReturnOrderBModel> result)
        {
            result.Code = CodeEnum.Error;
            result.Message = "申请退款失败，售后单将自动回滚，请重新操作或咨询管理员";
            //解除并发锁
            OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);
            return result;
        }

        /// <summary>
        /// 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理）
        /// </summary>
        /// <param name="returnOrder"></param>
        private void AutoRefundPay(ReturnOrder returnOrder)
        {
            //走自动退款任务，内部会完整的走完审核和确认退款逻辑
            orderRefundTaskRep.Insert(new Entity.Task.OrderRefundTask(returnOrder.MallID, returnOrder.ID));




            //var request = new AutoRefundPayRequest()
            //{
            //    MallID = order.MallID,
            //    ShopID = order.ShopID,
            //    UID = order.UID,
            //    UName = order.UserName,
            //    OrderID = order.ID,
            //    OrderDetailID = orderDetail.ID,
            //    ReturnOrderID = returnOrder.ID,
            //    Timestamp = DateTime.UtcNow.ToString(),
            //};
            //request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

            //return ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundPaySigned(request);
        }

        /// <summary>
        /// VOP申请售后
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <param name="applyReasonName"></param>
        /// <param name="applyReasonId"></param>
        /// <param name="channelAfsApplyId"></param>
        /// <returns></returns>
        public JDVOPRpcResult<bool> VopAfsCreateAfsApply(Order order, OrderDetail orderDetail, OrderSkuMapping skuMapping, int backQuantity, string thirdApplyId, string questionDesc)
        {
            JDVOPRpcResult<bool> result = new JDVOPRpcResult<bool>();

            long skuId = Convert.ToInt64(orderDetail.ProductSpecCode);
            long mainSkuId = Convert.ToInt64(orderDetail.ProductCode);
            long jdOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);
            string wareName = orderDetail.ProductName;

            //根据userAddress转换京东VOP需要的省市区ID
            JDVOPRpcResult<QueryAreaFourIdOpenRespModel> queryAreaIdResponse = JDVOPService.GetInstance.QueryAreaIdByDetailStr(order.MallID, order.Address());
            if (!queryAreaIdResponse.Success
                 || queryAreaIdResponse.Result.ProvinceId <= 0
                 || queryAreaIdResponse.Result.CityId <= 0
                 || queryAreaIdResponse.Result.CountyId <= 0)
            {
                result.Success = false;
                result.ResultMessage = "地址转换失败，请修改地址";
                return result;
            }

            return JDVOPService.GetInstance.VopAfsCreateAfsApply(orderDetail.MallID, jdOrderId, thirdApplyId, questionDesc, skuId, mainSkuId,
               wareName, backQuantity, order.UserName, order.Mobile, order.UserName,
                (int)queryAreaIdResponse.Result.ProvinceId, (int)queryAreaIdResponse.Result.CityId, (int)queryAreaIdResponse.Result.CountyId, order.Address());
        }

        /// <summary>
        /// 若是定制单需要确认定制单的 状态是否可以申请售后
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private Result<CustomOrder> CheckCustomOrder(Order order, OrderDetail orderDetail, int backQuantity)
        {
            var result = new Result<CustomOrder>();
            if (!CustomHelper.IsCustomOrder(order.OrderType)) { return result; }

            if (order.OrderType == OrderType.CustomTasteWine)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "该订单不支持退款";
                return result;
            }
            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID && x.OrderNo == order.OrderNo);
            if (customOrder == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "信息有误，未查询到定制单";
                return result;
            }
            if (customOrder.PayType == PayType.OfflineRemit)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "该订单不支持申请退款或售后";
                return result;
            }
            //|| customOrder.OrderType == CustomOrderType.SelfBuy 经销商自提支持退款 2023-08-23
            if (customOrder.OrderType == CustomOrderType.StaffBuy)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单不支持申请退款或售后";
                return result;
            }
            List<COrderStatus> corderStatusList = new List<COrderStatus>()
            {
                COrderStatus.UnCustom,
                COrderStatus.Accomplished,
                COrderStatus.Refunding,
                COrderStatus.SaleAftering,
            };
            if (customOrder.COrderStatus == COrderStatus.Customing || customOrder.COrderStatus == COrderStatus.PickUp)
            {
                result.Code = CodeEnum.Error;
                result.Message = "订单商品已进入定制阶段，不再支持退款，感谢您的惠顾";
                return result;
            }
            var customOrders = customOrderRep.GetList(x => x.OrderTradeID == order.OrderTradeID && x.OrderNo == order.OrderNo);
            if (customOrders.Count(x => x.COrderStatus == COrderStatus.Customing || x.COrderStatus == COrderStatus.PickUp) > 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "同笔交易存在订单已进入定制阶段，不再支持退款，感谢您的惠顾";
                return result;
            }
            if (customOrder.DeliverType == CDeliverTypeEnum.Deposit &&
                (customOrder.COrderStatus == COrderStatus.Send || customOrder.COrderStatus == COrderStatus.Accomplished))
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前订单不支持申请售后";
                return result;
            }
            if (customOrders.Count(x => x.DeliverType == CDeliverTypeEnum.Deposit &&
                (x.COrderStatus == COrderStatus.Send || x.COrderStatus == COrderStatus.Accomplished)) > 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "同笔交易存在订单已进入定制阶段，不再支持退款，感谢您的惠顾";
                return result;
            }
            if (!corderStatusList.Contains(customOrder.COrderStatus))
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前订单不可以申请售后";
                return result;
            }
            if (customOrders.Count(x => !corderStatusList.Contains(x.COrderStatus)) > 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "同笔交易存在订单不可以申请售后";
                return result;
            }
            if (order.OrderStatus != OrderStatus.Accomplished && customOrder.OrderDepositStatus != OrderDepositStatusEnum.MakeTag && customOrder.OrderPostStatus != OrderPostStatusEnum.MakeTag)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前订单不可以申请退款";
                return result;
            }
            if (customOrder.COrderStatus == COrderStatus.SaleAftering || customOrder.COrderStatus == COrderStatus.Refunding)
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var returnOrder = work.ReturnOrderRep.Get(x => x.OrderID == customOrder.OrderID && x.OrderDetailID == orderDetail.ID && x.Status == Status.Normal && x.ReturnOrderStatus != ReturnOrderStatus.Canceled);
                    if (returnOrder != null)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = returnOrder.ReturnOrderStatus == ReturnOrderStatus.Returned ? "当前不可以退款" : "当前正在退款中请稍后";
                        return result;
                    }
                }
            }
            //若是申请售后 需要校验申请数量 扣除转赠数量
            if (customOrder.COrderStatus != COrderStatus.UnCustom && customOrder.COrderStatus != COrderStatus.Refunding)
            {
                var customOrderDeatil = customOrderDetailRep.Get(x => x.OrderDetailID == orderDetail.ID);
                var giftRecords = giftRecordRep.GetList(x => x.UID == order.UID && x.COrderID == customOrder.ID && x.COrderDetailID == customOrderDeatil.ID && x.GiftStatus != GiftStatus.Canceled && x.Status == Status.Normal);
                int remaind = orderDetail.Quantity - orderDetail.BackQuantity - giftRecords.Sum(x => x.Quantity) - backQuantity;
                if (remaind < 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前售后数量大于可售后数量";
                    return result;
                }
            }

            result.Data = customOrder;
            return result;
        }

        /// <summary>
        /// 退款定制单状态调整
        /// </summary>
        /// <param name="data"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        public void CustomOrderUpdateReunding(CustomOrder data, Order order, OrderDetail orderDetail, long uid, string uName, ReturnOrder returnOrder, int backQuantity, OrderDetail returnOrderDetail)
        {
            if (!CustomHelper.IsCustomOrder(order.OrderType)) { return; }
            //定制单
            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID);
            double backServiceFee = Convert.ToDouble(Convert.ToDecimal(customOrder.BackServiceFee) + returnOrderDetail.BackServiceFee);
            decimal backServiceBonus = Convert.ToDecimal(customOrder.BackServiceBonus) + returnOrderDetail.BackServiceBonus;
            double subTotalPrice = Convert.ToDouble(Convert.ToDecimal(customOrder.SubTotalPrice) - returnOrder.ReturnAmount);
            double subTotalBonus = Convert.ToDouble(Convert.ToDecimal(customOrder.SubTotalPoints) - returnOrder.ReturnBonus);
            COrderStatus corderStatus = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderStatus.Refunding : COrderStatus.SaleAftering;
            customOrderRep.UpdateOne(x => x.ID == data.ID, x => x.Set(t => t.COrderStatus, corderStatus)
            .Set(t => t.SubTotalPrice, subTotalPrice).Set(t => t.SubTotalPoints, subTotalBonus)
            .Set(t => t.BackTotalPrice, Convert.ToDouble(Convert.ToDecimal(customOrder.BackTotalPrice) + returnOrder.ReturnAmount))
            .Set(t => t.BackPoints, Convert.ToDouble(Convert.ToDecimal(customOrder.BackPoints) + returnOrder.ReturnBonus))
            .Set(t => t.BackServiceFee, backServiceFee).Set(t => t.BackServiceBonus, backServiceBonus)
            .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));

            //定制单明细
            var customOrderDetail = customOrderDetailRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID);
            double backServiceFee1 = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.BackServiceFee) + returnOrderDetail.BackServiceFee);
            decimal backServiceBonus1 = Convert.ToDecimal(customOrderDetail.BackServiceBonus) + returnOrderDetail.BackServiceBonus;

            double subTotalPrice1 = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.SubTotalPrice) - returnOrder.ReturnAmount);
            double subTotalBonus1 = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.SubTotalPoints) - returnOrder.ReturnBonus);
            COrderDetailStatus status = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderDetailStatus.Refunding : COrderDetailStatus.SaleAftering;
            customOrderDetailRep.UpdateOne(x => x.OrderDetailID == orderDetail.ID && x.OrderID == order.ID, x => x.Set(t => t.COrderDetailStatus, status)
             .Set(t => t.SubTotalPrice, subTotalPrice1).Set(t => t.SubTotalPoints, subTotalBonus1)
             .Set(t => t.BackTotalPrice, Convert.ToDouble((decimal)customOrderDetail.BackTotalPrice + returnOrder.ReturnAmount))
             .Set(t => t.BackTotalPoints, Convert.ToDouble(Convert.ToDecimal(customOrderDetail.BackTotalPoints) + returnOrder.ReturnBonus))
             .Set(t => t.BackServiceFee, backServiceFee1).Set(t => t.BackServiceBonus, backServiceBonus1)
             .Inc(t => t.BackQuantity, backQuantity)
            .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 享库存申请退款
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="skuMapping"></param>
        /// <param name="backQuantity"></param>
        /// <param name="returnReason"></param>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        private async Task<Result<string>> XKCUNRefund(Order order, OrderDetail orderDetail, OrderSkuMapping skuMapping, int backQuantity, string returnReason, ReturnOrder returnOrder, List<string> codes)
        {
            var result = new Result<string>();
            if (codes.Count < backQuantity)
            {
                result.Code = CodeEnum.Error;
                result.Message = "售后数量超过可退数量";
                return result;
            }
            var res = await OrderCodeRefundService.GetInstance.Execute(new OrderCodeRefundRequest()
            {
                order_no = skuMapping.ThirdPartyOrderNo,
                problem_desc = returnReason,
                code = string.Join(",", codes.Take(backQuantity).ToList())
            }, order.MallID, order.OrderNo);
            if (res.code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "退款失败";
            }
            else
            {
                result.Data = res.data.refund_no;
                var refundMapp = new Refund3TPMapping()
                {
                    ThirdPartyOrderNo = skuMapping.ThirdPartyOrderNo,
                    ThirdPartySkuID = skuMapping.ThirdPartySkuID,
                    OrderID = order.ID,
                    OrderDetailID = orderDetail.ID,
                    ReturnOrderID = returnOrder.ID,
                    ReturnOrderDetailID = returnOrder.ReturnOrderDetailID,
                    ApplyID = res.data.refund_no,
                    ServiceID = res.data.refund_no,
                    productSource3TP = ProductSource3TP.XKCUN,
                    ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Request
                };
                refund3TPMappingRep.Insert(refundMapp);
            }
            return result;
        }

        /// <summary>
        /// 享库存 退款数量验证
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <returns></returns>
        public async Task<Result<List<string>>> CheckXKCUNBackQuantity(Order order, OrderDetail orderDetail, int backQuantity, OrderSkuMapping orderSkuMapp)
        {
            var result = new Result<List<string>>();

            if (orderSkuMapp == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "未找到对应的单号";
                return result;
            }
            var res = await GetOrderCodeService.GetInstance.Execute(new GetOrderCodeRequest { order_no = orderSkuMapp.ThirdPartyOrderNo }, order.MallID, order.OrderNo);
            //判断todo
            if (res.code != 1 || res.data == null || res.data.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "校验券码失败";
                return result;
            }
            if (res.data.Where(x => x.check_status == 0 && x.is_refund == 0).Count() < backQuantity)
            {
                result.Code = CodeEnum.Error;
                result.Message = "退款数量超过可退数量";
                return result;
            }
            result.Data = res.data.Where(x => x.check_status == 0 && x.is_refund == 0).Select(x => x.code).ToList();
            return result;
        }

        /// <summary>
        /// sku全退的情况 需要修改自提明细的状态
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderDetail"></param>
        private void UpdateOrderPickUpDetailStatus(Order order, OrderDetail orderDetail)
        {
            var pickUp = orderPickUpDetailRep.Get(o => o.OrderID == order.ID && o.OrderDetailID == orderDetail.ID);
            //如果已经核销了申请退了 不需要修改状态
            if (pickUp != null && pickUp.PickUpStatus != PickUpStatusEnum.Used)
            {
                pickUp.PickUpStatus = PickUpStatusEnum.NoUse;
                orderPickUpDetailRep.UpdateOne(o => o.ID == pickUp.ID, pickUp);
                // 有自提过期时间时,才处理 
                if (pickUp.Time > 0)
                {
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.UpdateTask(orderDetail.MallID, order.ID, orderDetail.ID);
                }
            }

        }

        /// <summary>
        /// 生成退单数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="mallConfig"></param>
        /// <param name="mallId"></param>
        /// <param name="backQuantity"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="shop"></param>
        /// <param name="returnNote"></param>
        /// <param name="returnReason"></param>
        /// <returns></returns>
        private Result<ReturnOrder, OrderDetail> initReturnOrders(Order order, OrderDetail orderDetail, MallConfig mallConfig, long mallId, int backQuantity, long uid, string uName, Mall.Entity.Shop shop, string returnNote, string returnReason)
        {
            Result<ReturnOrder, OrderDetail> result = new Result<ReturnOrder, OrderDetail>();

            #region 保存退单申请相关信息
            DateTime nowTime = DateTime.Now;
            //退款单 退款类型 自提备货后也可以申请退款
            ReturnOrderType returnOrderType = order.OrderStatus == OrderStatus.Payed ? ReturnOrderType.ReturnAmount : ReturnOrderType.ReturnProduct;
            if (order.DeliverType == DeliverType.StorePickup && order.OrderStatus == OrderStatus.Accepted)
            {
                returnOrderType = ReturnOrderType.ReturnAmount;
            }
            //线上发货 受理之后 申请退款
            else if (order.DeliveryMethod == DeliveryMethodEnum.Online_WxMini && order.OrderStatus == OrderStatus.Accepted)
            {
                returnOrderType = ReturnOrderType.ReturnAmount;
            }

            ReturnOrder returnOrder = new ReturnOrder()
            {
                ApplyReturnTime = nowTime,
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                OrderNo = order.OrderNo,
                RefundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(mallId),
                ShopName = shop.Name,
                ReturnNote = returnNote,
                ReturnReason = returnReason,
                Status = Status.Normal,
                ReturnOrderStatus = ReturnOrderStatus.Request,
                MallID = mallId,
                ShopID = order.ShopID,
                UID = uid,
                CreateTime = nowTime,
                UpdateTime = nowTime,
                Updator = uName,
                UpdatorID = uid,
                ReturnAmount = 0,//退款金额需要在下面综合计算
                ReturnBonus = 0, //退还积分需要在下面综合计算
                ReturnOrderType = returnOrderType,//是受理前的申请退款，还是受理后的申请售后
                ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Request,
                GroupID = order.GroupID,
                SourceMallID = order.SourceMallID,
                SourceShopID = order.SourceShopID
            };
            if (order.ProductSource3TP == ProductSource3TP.XKCUN)
            {
                returnOrder.ReturnOrderStatus = ReturnOrderStatus.Approved;
            }
            #endregion

            using (UnitOfWork work = new UnitOfWork())
            {
                //保存对应退单的订单详细
                var tuple = SaveReturnOrderDetail(uid, orderDetail.ID, backQuantity, work);
                var returnOrderDetail = tuple.Item1;
                work.Save();

                #region 退还金额和积分处理
                order.BackTotalPoints += Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.BackTotalPrice += Convert.ToDecimal(returnOrderDetail.BackPrice);
                returnOrder.ReturnAmount = Convert.ToDecimal(returnOrderDetail.BackPrice);
                returnOrder.ReturnBonus = Convert.ToDecimal(returnOrderDetail.BackPoints);
                //returnOrderDetail = work.OrderDetailRep.GetList(x => x.SourceOrderDetailID == orderDetail.ID && x.OrderMode == OrderMode.ReplenishOrder, readPreference: EntityFramework.Repository.ReadPreference.Primary).OrderByDescending(x => x.CreateTime).FirstOrDefault();
                returnOrder.ReturnOrderDetailID = returnOrderDetail.ID;

                order.TotalPoints2 = order.TotalPoints2 - Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus.Value;
                order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
                order.BackServiceFee += returnOrderDetail.BackServiceFee;
                order.BackParkingFee += returnOrderDetail.BackParkingFee;

                order.IsRefunding = true;//表示当前订单正在退款

                #endregion

                var orderHistory = OrderBusiness.GetInstance.AddOld(order.ID, uid, uName);
                OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, uName, "创建猫酷退款单", OrderOperateType.Refund_Create);

                //修改订单退单数据

                var res = work.OrderRep.ApplyRefundOrder(uid, uName, order.ID, order.BackTotalPoints, order.BackTotalPrice, order.TotalPoints2, order.BackServiceFee, order.BackParkingFee);

                if (res != 1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                    return result;
                }
                //修改订单明细数据
                var BackQuantity = orderDetail.BackQuantity += returnOrderDetail.BackQuantity;
                var BackPrice = orderDetail.BackPrice += returnOrderDetail.BackPrice;
                var BackPoints = orderDetail.BackPoints += returnOrderDetail.BackPoints;
                var BackServiceFee = orderDetail.BackServiceFee += returnOrderDetail.BackServiceFee;
                var ServiceFee = orderDetail.ServiceFee -= returnOrderDetail.BackServiceFee;
                var SubTotalPrice2 = orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                var SubTotalPoints2 = orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                orderDetail.BackParkingFee += returnOrderDetail.BackParkingFee;
                var resOD = work.OrderDetailRep.ApplyRefundOrderDetail(uid, uName, orderDetail.ID, BackQuantity, BackPrice, BackPoints, SubTotalPrice2, SubTotalPoints2, BackServiceFee, orderDetail.BackParkingFee);
                if (resOD != 1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                    return result;
                }
                //保存退单申请
                work.ReturnOrderRep.Add(returnOrder);
                work.OrderRep.Update(order);
                work.Save();
                //保存订单变更记录
                if (tuple.Item2 != null && tuple.Item2.PromotionItems.Count > 0)
                {
                    tuple.Item2.OrderID = returnOrder.OrderID;
                    tuple.Item2.ReturnOrderID = returnOrder.ID;
                    tuple.Item2.OrderDetailId = returnOrderDetail.ID;
                    tuple.Item2.Updator = uName;
                    tuple.Item2.UpdatorID = uid;
                    tuple.Item2.OrderNo = returnOrderDetail.OrderNo;
                    orderPromotionDetailRep.Insert(tuple.Item2);
                }
                //保存订单变更记录
                OrderBusiness.GetInstance.AddNew(orderHistory);
                result.Data2 = returnOrderDetail;
            }

            result.Data = returnOrder;
            return result;
        }

        /// <summary>
        /// 用户-确认退货，填写物流单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="mallId"></param>
        /// <param name="eCompany"></param>
        /// <param name="eNumber"></param>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        public Result UserDelivered(long uid, string uName, long mallId, long eCompany, string eNumber, long returnOrderId)
        {
            Result result = new Result();
            List<long> joinedExpressIDs = new List<long>();
            var service = new ExpressService();
            long orderID = 0;
            try
            {

                using (UnitOfWork work = new UnitOfWork())
                {
                    var returnOrder = work.ReturnOrderRep.Get(x => x.ID == returnOrderId);
                    var order = work.OrderRep.Get(returnOrder.OrderID);
                    var returnOrderDetail = work.OrderDetailRep.Get(returnOrder.ReturnOrderDetailID);

                    #region 基础数据校验

                    if (order == null || order.ID == 0 || returnOrderDetail == null || returnOrderDetail.ID == 0 || returnOrder == null || returnOrder.ID == 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "更新物流数据失败，数据异常，请刷新页面或联系系统管理员";
                        return result;
                    }

                    orderID = order.ID;

                    if (eCompany <= 0 || string.IsNullOrEmpty(eNumber))
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "请选择物流公司并填写物流信息";
                        return result;
                    }

                    if (returnOrder.ReturnOrderStatus != ReturnOrderStatus.Approved
                        && returnOrder.ReturnOrderStatus != ReturnOrderStatus.Delivering)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "退单状态不支持填写物流信息，请重新发起或联系系统管理员";
                        return result;
                    }

                    if (!string.IsNullOrEmpty(returnOrder.ECompany) && !string.IsNullOrEmpty(returnOrder.ENumber))
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "不支持多次填写物流单号，请重新发起或联系系统管理员";
                        return result;
                    }

                    #endregion

                    #region 访问快递100接口
                    Express express = new Express();
                    var NewExpressCompany = expressCompanyRep.Get(x => x.ID == eCompany);

                    express = service.AddExpress(order, NewExpressCompany, eNumber, uid, uName, returnOrderId, returnOrder.RefundNo);
                    express.Updator = uName;
                    express.UpdatorID = uid;
                    joinedExpressIDs.Add(express.ID);
                    ShoppingMall.General.Helper.SubscribeKuaidi100(express);
                    service.Success(express);
                    #endregion

                    #region 开普勒订单，回传客户发货信息
                    if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                    {
                        var returnAddress = ReturnAddressBusiness.GetInstance.GetShopAddressByReturnOrderID(returnOrderId);
                        if (returnAddress != null)
                        {
                            var refund3tpMappingList = refund3TPMappingRep.GetList(x => x.ReturnOrderID == returnOrderId);

                            foreach (var refund3tpMapping in refund3tpMappingList)
                            {
                                #region 回参客户发货信息

                                //一次调用，失败后不会影响退货流程
                                JDCPTBusiness.GetInstance.PostBackLogistics(refund3tpMapping.ServiceID, NewExpressCompany.CompanyName, eNumber, mallId);

                                #endregion
                            }
                        }
                    }
                    #endregion

                    #region VOP订单，回传客户发货信息
                    if (order.ProductSource3TP == ProductSource3TP.JDVOP)
                    {
                        var orderDetail = work.OrderDetailRep.Get(returnOrderDetail.SourceOrderDetailID);
                        var skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDVOP);

                        long skuId = Convert.ToInt64(orderDetail.ProductSpecCode);
                        long jdOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);
                        //一次调用，失败后不会影响退货流程
                        JDVOPService.GetInstance.VopAfsUpdateSendInfo(order.MallID, returnOrder.ID.ToString(), jdOrderId, returnOrderDetail.BackQuantity, eNumber, skuId, NewExpressCompany.CompanyName, 10);
                    }
                    #endregion

                    var res = work.ReturnOrderRep.UserDelivered(uid, uName, eCompany, eNumber, returnOrder.ID);
                    if (res != 1)
                    {
                        //失败后，把刚加入进去的express删除
                        service.DeleteSpecfiedExpress(orderID, joinedExpressIDs);
                        result.Code = CodeEnum.Error;
                        result.Message = "更新物流数据失败，更新失败，请刷新页面或联系系统管理员";
                        return result;
                    }
                }

            }
            catch (Exception ex)
            {
                //失败后，把刚加入进去的express删除
                service.DeleteSpecfiedExpress(orderID, joinedExpressIDs);
                result.Code = CodeEnum.Error;
                result.Message = "更新异常，请刷新页面或联系系统管理员";
            }
            return result;
        }

        /// <summary>
        /// 用户 - 取消退款
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="mallId"></param>
        /// <param name="returnOrderId"></param>
        /// <param name="returmCustom">是否退定制单</param>
        /// <returns></returns>
        public Result CancelReturnOrder(long uid, string uName, long mallId, long returnOrderId, bool isJDSaleSucess = true, bool returmCustom = false)
        {
            Result result = new Result();
            Order order = null;
            OrderDetail returnOrderDetail = null;
            OrderDetail orderDetail = null;
            ReturnOrder returnOrder = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                returnOrder = work.ReturnOrderRep.Get(x => x.ID == returnOrderId);
                order = work.OrderRep.Get(returnOrder.OrderID);
                returnOrderDetail = work.OrderDetailRep.Get(returnOrder.ReturnOrderDetailID);
                orderDetail = work.OrderDetailRep.Get(returnOrderDetail.SourceOrderDetailID);
            }

            #region 基础数据校验

            if (order == null || order.ID == 0 || orderDetail == null || orderDetail.ID == 0 || returnOrderDetail == null || returnOrderDetail.ID == 0 || returnOrder == null || returnOrder.ID == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "数据异常，请刷新页面或联系系统管理员";
                return result;
            }

            if (returnOrder.ReturnOrderStatus != ReturnOrderStatus.Request
                && returnOrder.ReturnOrderStatus != ReturnOrderStatus.Approved)
            {
                result.Code = CodeEnum.Error;
                result.Message = "不支持取消退款，请重新发起或联系系统管理员";
                return result;
            }

            #endregion

            #region 退款单审核通过之后，不支持京东售后单取消
            if (order.ProductSource3TP == ProductSource3TP.JD)
            {
                if (returnOrder.ReturnOrderStatus == ReturnOrderStatus.Approved)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该笔订单正在退款，不支持取消退款，请重新发起或联系系统管理员";
                    return result;
                }
            }

            #endregion

            #region 取消京东售后单
            if (order.ProductSource3TP == ProductSource3TP.JD && isJDSaleSucess == true)
            {
                var refund3TPMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == returnOrderId);

                if (refund3TPMappings != null && refund3TPMappings.Count > 0)
                {
                    bool canJDcancal = true;
                    foreach (var refund3TPMapping in refund3TPMappings)
                    {
                        #region 查询售后单是否可以取消

                        SaleDetailInfoRequest saleDetailInfoRequest = new SaleDetailInfoRequest(order.UID)
                        {
                            serviceId = refund3TPMapping.ServiceID
                        };

                        var saleDetailInfoRes = JDOrderService.GetInstance.InvokeJDAPI<SaleDetailInfoResponse>(saleDetailInfoRequest, JDUrlConfig.SaleDetailInfo);

                        if (saleDetailInfoRes.success == false || saleDetailInfoRes.value.cancel == false)
                        {
                            canJDcancal = false;
                            break;//存在任何一笔不支持取消的京东售后单时，都不能取消猫酷售后单
                        }

                        #endregion
                    }

                    if (canJDcancal == false)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "第三方售后单不支持取消，请重新发起或联系系统管理员";
                        return result;
                    }

                    foreach (var refund3TPMapping in refund3TPMappings)
                    {
                        SaleCancelRequest saleCancelRequest = new SaleCancelRequest(order.UID)
                        {
                            serviceId = refund3TPMapping.ServiceID,
                        };
                        var saleCancelRes = JDOrderService.GetInstance.InvokeJDAPI<SaleCancelResponse>(saleCancelRequest, JDUrlConfig.SaleCancel);

                        refund3TPMappingRep.UpdateOne(x => x.ID == refund3TPMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Canceled));

                    }

                    OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, uName, "取消京东退款单", OrderOperateType.Refund_Create_3tp);

                }
                else
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未查询到第三方售后单数据，请重新发起或联系系统管理员";
                    return result;
                }

            }
            #endregion

            #region 取消京东开普勒售后单
            if (order.ProductSource3TP == ProductSource3TP.JDCPT && isJDSaleSucess == true)
            {
                //注意：开普勒是单品单件的方式生成售后单，但是我们退款是单品多件，所以可以查询到多条对应关系
                var refund3TPMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == returnOrderId);

                if (refund3TPMappings.Any(x => string.IsNullOrEmpty(x.ServiceID)))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "数据未准备完整，请刷新后重试";
                    return result;
                }

                if (refund3TPMappings != null && refund3TPMappings.Count > 0)
                {
                    //* 存在一个问题：如果售后3个，但是前两个取消成功，最后一个取消失败，如何处理？
                    foreach (var refund3TPMapping in refund3TPMappings)
                    {
                        CPT_CancelAfsServiceRequest cancelAfsServiceRequest = new CPT_CancelAfsServiceRequest()
                        {
                            ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                            cancelAfsServiceParam = new CancelAfsServiceParam()
                            {
                                pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                                afsServiceId = Convert.ToInt64(refund3TPMapping.ServiceID)
                            }
                        };
                        var saleCancelRes = CancelAfsServiceService.GetInstance.InvokeSync(cancelAfsServiceRequest, mallId, refund3TPMapping.ServiceID, ThirdApiType.JDCPT);

                        refund3TPMappingRep.UpdateOne(x => x.ID == refund3TPMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Canceled));

                    }

                    OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, uName, "取消京东退款单", OrderOperateType.Refund_Create_3tp);

                }
                else
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未查询到第三方售后单数据，请重新发起或联系系统管理员";
                    return result;
                }

            }
            #endregion

            #region 取消京东VOP售后单
            if (order.ProductSource3TP == ProductSource3TP.JDVOP && isJDSaleSucess == true)
            {
                var skuMapping = OrderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDVOP);
                long jdOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);
                var cancelRes = JDVOPService.GetInstance.VopAfsCancelAfsApply(order.MallID, returnOrder.ID.ToString(), jdOrderId);
                if (!cancelRes.Success || !cancelRes.Result)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前VOP售后单不支持取消，请重新发起或联系系统管理员";
                    return result;
                }

            }
            #endregion

            #region 取消京东VOP售后单
            if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前京东全球购订单不支持取消，请耐心等待申请结果";
                return result;
            }
            #endregion

            #region 取消猫酷退款单

            using (UnitOfWork work = new UnitOfWork())
            {
                //更新退单
                returnOrder.ReturnOrderStatus = ReturnOrderStatus.Canceled;
                returnOrder.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Canceled;
                returnOrder.UserCancelTime = DateTime.Now;
                returnOrder.UpdatorID = uid;
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.Updator = uName;

                //更新订单明细
                orderDetail.IsAllRefund = false;
                orderDetail.IsRefunding = false;
                orderDetail.BackQuantity -= returnOrderDetail.BackQuantity;
                orderDetail.BackPrice = Convert.ToDouble(Convert.ToDecimal(orderDetail.BackPrice) - Convert.ToDecimal(returnOrderDetail.BackPrice));
                orderDetail.BackPoints = Convert.ToDouble(Convert.ToDecimal(orderDetail.BackPoints) - Convert.ToDecimal(returnOrderDetail.BackPoints));
                orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                orderDetail.UpdatorID = uid;
                orderDetail.UpdateTime = DateTime.Now;
                orderDetail.Updator = uName;
                orderDetail.BackParkingFee -= returnOrderDetail.BackParkingFee;
                #region 判断是否曾经退款成功过
                //取消退款申请后，如果backQuantity还是大于0，说明之前有成功退款过,否则表示没有退款过
                if (orderDetail.BackQuantity > 0)
                {
                    orderDetail.IsRefund = true;
                }
                else
                {
                    orderDetail.IsRefund = false;
                }

                #endregion

                //更新退款单明细
                returnOrderDetail.Status = Status.Deleted;
                returnOrderDetail.OrderDetailStatus = OrderDetailStatus.SystemClose;
                returnOrderDetail.UpdatorID = uid;
                returnOrderDetail.UpdateTime = DateTime.Now;
                returnOrderDetail.Updator = uName;

                var orderHistory = OrderBusiness.GetInstance.AddOld(returnOrder.OrderID, uid, uName);
                order.UpdatorID = uid;
                order.Updator = uName;
                order.UpdateTime = DateTime.Now;
                order.BackTotalPoints -= Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.BackTotalPrice -= Convert.ToDecimal(returnOrderDetail.BackPrice);
                order.TotalPoints2 = order.TotalPoints2 + Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
                order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus;
                order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
                order.BackParkingFee -= returnOrderDetail.BackParkingFee;

                #region 判断是否订单是否还有其它正在退款的退款单

                var allProcessingReturnOrder = work.ReturnOrderRep.GetList(x => x.OrderID == order.ID && x.ID != returnOrderId &&
                                        (x.ReturnOrderStatus == ReturnOrderStatus.Approved
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Delivering
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Request
                                        || x.ReturnOrderStatus == ReturnOrderStatus.WaitReturn)).ToList();

                if (allProcessingReturnOrder.Count > 0)
                {
                    order.IsRefunding = true;
                }
                else
                {
                    order.IsRefunding = false;
                }

                #endregion

                work.context.Update<ReturnOrder>(returnOrder);
                work.context.Update<OrderDetail>(orderDetail);
                work.context.Update<OrderDetail>(returnOrderDetail);
                work.context.Update<Order>(order);
                work.context.SaveChanges();
                OrderBusiness.GetInstance.AddNew(orderHistory);
                //更新订单优惠明细
                CancelOrderPromotionDetail(orderDetail, returnOrderDetail, returnOrder);

                OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, uName, "取消猫酷退款单", OrderOperateType.Refund_Cancel);
            }

            #endregion

            #region 如果是自提的订单 sku全退 驳回需要 修改自提明细订单的状态
            UpdateOrderPickUpDetail(order.ID, orderDetail);
            #endregion

            #region 如果是电子券订单，需要解冻CouponOrderDetail

            if (orderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                OrderCouponBusiness.GetInstance.ThawCouponByOrderDetailId(order.MallID, order.UID, order.UserName, (int)order.DataSource, orderDetail);
            }

            #endregion

            if (!returmCustom) return result;
            //如果是定制单则需要修改定制单相关状态
            CustomOrderRefundCancel(order, orderDetail, uid, uName, returnOrder, returnOrderDetail);

            return result;
        }

        /// <summary>
        /// 修改定制单 取消申请售后
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="returnOrder"></param>
        /// <param name="returnOrderDetail"></param>
        private void CustomOrderRefundCancel(Order order, OrderDetail orderDetail, long uid, string uName, ReturnOrder returnOrder, OrderDetail returnOrderDetail)
        {
            if (!CustomHelper.IsCustomOrder(order.OrderType)) { return; }
            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID && x.OrderNo == order.OrderNo);
            var customOrderDetails = customOrderDetailRep.GetList(x => x.OrderID == order.ID);

            double backServiceFee = Convert.ToDouble(Convert.ToDecimal(customOrder.BackServiceFee) - returnOrderDetail.BackServiceFee);
            decimal backServiceBonus = Convert.ToDecimal(customOrder.BackServiceBonus) - returnOrderDetail.BackServiceBonus;
            double subTotalPrice = Convert.ToDouble(Convert.ToDecimal(customOrder.SubTotalPrice) + returnOrder.ReturnAmount);
            double subTotalBonus = Convert.ToDouble(Convert.ToDecimal(customOrder.SubTotalPoints) + returnOrder.ReturnBonus);

            var currCOrderDetail = customOrderDetails.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);

            //只有是最后一笔才修改订单状态
            if (customOrderDetails.Count == 1)
            {
                COrderStatus customOrderStatus = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderStatus.UnCustom : COrderStatus.Accomplished;
                customOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x.Set(t => t.COrderStatus, customOrderStatus)
                .Set(t => t.SubTotalPrice, subTotalPrice).Set(t => t.SubTotalPoints, subTotalBonus)
                .Set(t => t.BackServiceFee, backServiceFee).Set(t => t.BackServiceBonus, backServiceBonus)
                .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                customOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x
                    .Set(t => t.SubTotalPrice, subTotalPrice).Set(t => t.SubTotalPoints, subTotalBonus)
                .Set(t => t.BackServiceFee, backServiceFee).Set(t => t.BackServiceBonus, backServiceBonus)
                   .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));
            }
            double backServiceFee1 = Convert.ToDouble(Convert.ToDecimal(currCOrderDetail.BackServiceFee) - returnOrderDetail.BackServiceFee);
            decimal backServiceBonus1 = Convert.ToDecimal(currCOrderDetail.BackServiceBonus) - returnOrderDetail.BackServiceBonus;
            double subTotalPrice1 = Convert.ToDouble(Convert.ToDecimal(currCOrderDetail.SubTotalPrice) + returnOrder.ReturnAmount);
            double subTotalBonus1 = Convert.ToDouble(Convert.ToDecimal(currCOrderDetail.SubTotalPoints) + returnOrder.ReturnBonus);
            COrderDetailStatus corderDetailStatus = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderDetailStatus.UnCustom : COrderDetailStatus.Customed;

            customOrderDetailRep.UpdateOne(x => x.OrderDetailID == orderDetail.ID && x.OrderID == order.ID, x => x.Set(t => t.COrderDetailStatus, corderDetailStatus)
              .Set(t => t.SubTotalPrice, subTotalPrice1).Set(t => t.SubTotalPoints, subTotalBonus1)
              .Set(t => t.BackServiceFee, backServiceFee1).Set(t => t.BackServiceBonus, backServiceBonus1)
              .Inc(t => t.BackQuantity, -returnOrderDetail.BackQuantity)
              .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));

            //// 取消退单修改分销单相关数据
            //CustomOrderBusiness.GetInstance.CancemDrpOrderReturn(returnOrder);
        }



        /// <summary>
        /// 取消订单时 sku全退的情况 需要修改自提明细的状态
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderDetail"></param>
        private void UpdateOrderPickUpDetail(long orderID, OrderDetail orderDetail)
        {
            var pickUp = orderPickUpDetailRep.Get(o => o.OrderID == orderID && o.OrderDetailID == orderDetail.ID && o.PickUpStatus == PickUpStatusEnum.NoUse);
            if (pickUp != null)
            {
                pickUp.PickUpStatus = PickUpStatusEnum.UnUse;
                orderPickUpDetailRep.UpdateOne(o => o.ID == pickUp.ID, pickUp);
            }
        }

        /// <summary>
        /// 更新订单优惠明细
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="returnOrderDetail"></param>
        /// <param name="returnOrder"></param>
        private void CancelOrderPromotionDetail(OrderDetail orderDetail, OrderDetail returnOrderDetail, ReturnOrder returnOrder)
        {
            var orderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            if (orderPromotionDetail == null || orderPromotionDetail.PromotionItems == null)
            {
                return;
            }

            var returnOrderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == returnOrderDetail.ID && o.ReturnOrderID == returnOrder.ID && o.Type == OrderPromotionDetailType.OrderBack);
            if (returnOrderPromotionDetail == null || returnOrderPromotionDetail.PromotionItems == null)
            {
                return;
            }
            orderPromotionDetail.PromotionItems.ForEach(x =>
            {
                var info = returnOrderPromotionDetail.PromotionItems.FirstOrDefault(o => o.CouponCode == x.CouponCode && o.Type == x.Type && o.VCode == x.VCode);
                if (info != null)
                {
                    x.SubPromotionPrice += info.BackPromotionPrice;
                    x.SubPromotionPoints += info.BackPromotionPoints;
                    x.BackPromotionPrice -= info.BackPromotionPrice;
                    x.BackPromotionPoints -= info.BackPromotionPoints;
                    x.SubSCAmount += info.BackSCAmount;
                    x.BackSCAmount -= info.BackSCAmount;
                }
            });
            orderPromotionDetailRep.UpdateOne(o => o.ID == orderPromotionDetail.ID, orderPromotionDetail);
        }

        /// <param name="orderId"></param>
        /// <param name="work"></param>
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <param name="work"></param>
        private List<OrderDetail> SaveReturnOrderDetail(long uid, long orderId, UnitOfWork work)
        {
            var orderDetails = work.OrderDetailRep.GetList(orderId);
            var returnOrderDetails = new List<OrderDetail>();

            foreach (var orderDetail in orderDetails)
            {
                var returnOrderDetail = new OrderDetail()
                {
                    BackPoints = Convert.ToDouble(orderDetail.Points) * Convert.ToDouble(orderDetail.Quantity),
                    BackPrice = Convert.ToDouble(orderDetail.SalePrice) * Convert.ToDouble(orderDetail.Quantity),
                    BackQuantity = orderDetail.Quantity,
                    ClientRemark = orderDetail.ClientRemark,
                    DiscountPrice = orderDetail.DiscountPrice,
                    ExpensesType = orderDetail.ExpensesType,
                    InventoryThirdType = orderDetail.InventoryThirdType,
                    MallID = orderDetail.MallID,
                    MarketPrice = orderDetail.MarketPrice,
                    OrderDetailStatus = OrderDetailStatus.Refunding,
                    OrderID = orderDetail.OrderID,
                    OrderMode = OrderMode.ReplenishOrder,
                    OrderNo = orderDetail.OrderNo,
                    OrderProcessState = orderDetail.OrderProcessState,
                    OrderTradeID = 0,
                    OrderTradeNo = "",
                    Points = orderDetail.Points,
                    Price = orderDetail.Price,
                    ProductCode = orderDetail.ProductCode,
                    ProductPrepaidType = orderDetail.ProductPrepaidType,
                    ProductID = orderDetail.ProductID,
                    ProductName = orderDetail.ProductName,
                    ProductRemark1 = orderDetail.ProductRemark1,
                    ProductRemark2 = orderDetail.ProductRemark2,
                    ProductSpecCode = orderDetail.ProductSpecCode,
                    PropertyIds = orderDetail.PropertyIds,
                    PropertyNames = orderDetail.PropertyNames,
                    PropertyValueIds = orderDetail.PropertyValueIds,
                    PropertyValueNames = orderDetail.PropertyValueNames,
                    Quantity = orderDetail.Quantity,
                    SalePrice = orderDetail.SalePrice,
                    ShopID = orderDetail.ShopID,
                    SourceOrderDetailID = orderDetail.ID,
                    Status = Mc.Mall.Enum.Status.Normal,
                    SubTotalPoints = 0,
                    SubTotalPoints2 = 0,
                    SubTotalPrice = 0,
                    SubTotalPrice2 = 0,
                    UID = uid,
                    VipCode = orderDetail.VipCode,
                };
                returnOrderDetails.Add(returnOrderDetail);
                work.OrderDetailRep.Add(returnOrderDetail);
                //work.Save();
            }
            return returnOrderDetails;
        }

        /// <summary>
        /// 保存退单明细  -新逻辑，针对商品退款
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <param name="work"></param>
        private Tuple<OrderDetail, OrderPromotionDetail> SaveReturnOrderDetail(long uid, long orderDetailId, int backQuantity, UnitOfWork work)
        {
            //获取订单明细
            var orderDetail = work.OrderDetailRep.Get(orderDetailId);
            var tuple = GetBackPrice(orderDetail, backQuantity);
            //生成退款单明细数据
            var returnOrderDetail = new OrderDetail()
            {
                BackPoints = tuple.Item3,
                //退的时候税费也要退掉
                BackPrice = Convert.ToDouble(Convert.ToDecimal(tuple.Item1) + orderDetail.TaxAmount),
                BackQuantity = backQuantity,
                ClientRemark = orderDetail.ClientRemark,
                DiscountPrice = orderDetail.DiscountPrice,
                ExpensesType = orderDetail.ExpensesType,
                InventoryThirdType = orderDetail.InventoryThirdType,
                MallID = orderDetail.MallID,
                MarketPrice = orderDetail.MarketPrice,
                OrderDetailStatus = OrderDetailStatus.Refunding,
                OrderID = orderDetail.OrderID,
                OrderMode = OrderMode.ReplenishOrder,
                OrderNo = orderDetail.OrderNo,
                OrderProcessState = orderDetail.OrderProcessState,
                OrderTradeID = 0,
                OrderTradeNo = "",
                Points = orderDetail.Points,
                Price = orderDetail.Price,
                ProductCode = orderDetail.ProductCode,
                ProductPrepaidType = orderDetail.ProductPrepaidType,
                ProductID = orderDetail.ProductID,
                ProductName = orderDetail.ProductName,
                ProductRemark1 = orderDetail.ProductRemark1,
                ProductRemark2 = orderDetail.ProductRemark2,
                ProductSpecCode = orderDetail.ProductSpecCode,
                PropertyIds = orderDetail.PropertyIds,
                PropertyNames = orderDetail.PropertyNames,
                PropertyValueIds = orderDetail.PropertyValueIds,
                PropertyValueNames = orderDetail.PropertyValueNames,
                Quantity = orderDetail.Quantity,
                SalePrice = orderDetail.SalePrice,
                ShopID = orderDetail.ShopID,
                SourceOrderDetailID = orderDetail.ID,
                Status = Mc.Mall.Enum.Status.Normal,
                SubTotalPoints = 0,
                SubTotalPoints2 = 0,
                SubTotalPrice = 0,
                SubTotalPrice2 = 0,
                UID = uid,
                VipCode = orderDetail.VipCode,
                OrlSalePoint = orderDetail.OrlSalePoint,
                OrlSalePrice = orderDetail.OrlSalePrice,
                BackServiceFee = orderDetail.ServiceFee * backQuantity / orderDetail.Quantity,
                BackParkingFee = orderDetail.ParkingFee * backQuantity / orderDetail.Quantity,
                SourceShopID = orderDetail.SourceShopID,
                SourceMallID = orderDetail.SourceMallID

            };
            var orderreturnDetail = work.OrderDetailRep.Add(returnOrderDetail);
            return new Tuple<OrderDetail, OrderPromotionDetail>(orderreturnDetail, tuple.Item2);

        }

        /// <summary>
        /// 计算退款金额 新逻辑
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <returns></returns>
        public Tuple<double, OrderPromotionDetail, double> GetBackPrice(OrderDetail orderDetail, int backQuantity, bool updatePromotion = true)
        {

            if (!orderDetail.OrlSalePrice.HasValue)
            {

                return new Tuple<double, OrderPromotionDetail, double>(Convert.ToDouble(orderDetail.SalePrice) * Convert.ToDouble(backQuantity), null, Convert.ToDouble(orderDetail.Points) * Convert.ToDouble(backQuantity));
            }
            var orderPromoteDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            decimal price = 0;
            decimal points = 0;
            var promotionItems = new List<PromotionItem>();
            if (orderPromoteDetail != null)
            {
                decimal promotionPrice = orderPromoteDetail.PromotionItems.Sum(x => x.SubPromotionPrice);
                decimal promotionPoines = orderPromoteDetail.PromotionItems.Sum(x => x.SubPromotionPoints);
                //数据优惠金额都为0时，说明没有参与优惠，按照原来的逻辑来
                if (promotionPrice == 0 && promotionPoines == 0)
                {
                    var tup = GetBackPriceAndPoints(orderDetail, backQuantity);
                    return new Tuple<double, OrderPromotionDetail, double>(tup.Item1, null, tup.Item2);
                }

                if (orderDetail.BackQuantity + backQuantity != orderDetail.Quantity)
                {
                    //若存在积分抵现，需要先把积分的部分减掉 再计算(本来兑换比例就不一样，不能一起计算)
                    decimal pointsCash = Math.Abs(orderPromoteDetail.PromotionItems.Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.SubPromotionPoints));
                    if (orderPromoteDetail.PromotionItems.Exists(x => x.Type == PromotionType.PointsCash))
                    {
                        orderDetail.SubTotalPoints -= pointsCash;
                    }
                    orderPromoteDetail.PromotionItems.ForEach(x =>
                    {
                        var backPromotionPrice = Math.Floor(x.PromotionPrice * backQuantity * 100 / orderDetail.Quantity) / 100;
                        var backPromotionPoints = Math.Floor(x.PromotionPoints * backQuantity * 100 / orderDetail.Quantity) / 100;
                        var backSCAmount = Math.Floor(x.SCAmount * backQuantity * 100 / orderDetail.Quantity) / 100;
                        //积分动态抵扣需要额外计算
                        if (x.Type == PromotionType.PointsCash)
                        {
                            var rate = Math.Floor(backPromotionPrice / x.RateMoney);//需要等比例
                            backPromotionPrice = rate * x.RateMoney;
                            backPromotionPoints = -rate * x.RatePoints;
                            backSCAmount = Math.Floor(x.SCAmount * backPromotionPrice / x.PromotionPrice) / 100;
                        }

                        promotionItems.Add(new PromotionItem
                        {
                            CouponCode = x.CouponCode,
                            CouponID = x.CouponID,
                            BackPromotionPrice = backPromotionPrice,
                            BackPromotionPoints = backPromotionPoints,
                            BackSCAmount = backSCAmount,
                            RefId = x.RefId,
                            ShopIds = x.ShopIds,
                            Type = x.Type,
                            VCode = x.VCode,
                            RefItemId = x.RefItemId,
                        });
                        x.SubPromotionPrice = x.SubPromotionPrice - backPromotionPrice;
                        x.SubPromotionPoints = x.SubPromotionPoints - backPromotionPoints;
                        x.SubSCAmount = x.SubSCAmount - backSCAmount;

                        x.BackPromotionPrice += backPromotionPrice;
                        x.BackPromotionPoints += backPromotionPoints;
                        x.BackSCAmount += backSCAmount;
                    });

                    price = Math.Ceiling(orderDetail.SubTotalPrice * 100 * backQuantity / orderDetail.Quantity) / 100;
                    points = Math.Ceiling(orderDetail.SubTotalPoints * backQuantity / orderDetail.Quantity);
                    //还原回去
                    if (orderPromoteDetail.PromotionItems.Exists(x => x.Type == PromotionType.PointsCash))
                    {
                        orderDetail.SubTotalPoints += pointsCash;
                    }
                    if (promotionItems.Exists(x => x.Type == PromotionType.PointsCash))
                    {
                        points += Math.Abs(promotionItems.Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.BackPromotionPoints));
                    }
                }
                else
                {
                    orderPromoteDetail.PromotionItems.ForEach(x =>
                    {
                        promotionItems.Add(new PromotionItem
                        {
                            CouponCode = x.CouponCode,
                            CouponID = x.CouponID,
                            BackPromotionPrice = x.SubPromotionPrice,
                            BackPromotionPoints = x.SubPromotionPoints,
                            BackSCAmount = x.SubSCAmount,
                            RefId = x.RefId,
                            ShopIds = x.ShopIds,
                            Type = x.Type,
                            VCode = x.VCode,
                            RefItemId = x.RefItemId,
                        });

                        x.BackPromotionPrice = x.SubPromotionPrice;
                        x.BackPromotionPoints = x.SubPromotionPoints;
                        x.BackSCAmount = x.SubSCAmount;

                        x.SubPromotionPrice = 0;
                        x.SubPromotionPoints = 0;
                        x.SubSCAmount = 0;
                    });
                    price = Convert.ToDecimal(orderDetail.SubTotalPrice2);
                    points = Convert.ToDecimal(orderDetail.SubTotalPoints2);
                }
                if (orderPromoteDetail != null && orderPromoteDetail.PromotionItems.Count > 0 && updatePromotion)
                {
                    orderPromotionDetailRep.UpdateOne(o => o.ID == orderPromoteDetail.ID, orderPromoteDetail);
                }
                var info = new OrderPromotionDetail();
                info.CreateTime = DateTime.Now;
                info.Type = OrderPromotionDetailType.OrderBack;
                info.UpdateTime = DateTime.Now;
                info.PromotionItems = promotionItems;
                info.MallID = orderDetail.MallID;
                info.ShopID = orderDetail.ShopID;
                info.ProductBonus = orderPromoteDetail.ProductBonus;
                info.ProductMoney = orderPromoteDetail.ProductMoney;

                return new Tuple<double, OrderPromotionDetail, double>(Convert.ToDouble(price), info, Convert.ToDouble(points));
            }
            else
            {
                var tup = GetBackPriceAndPoints(orderDetail, backQuantity);
                return new Tuple<double, OrderPromotionDetail, double>(tup.Item1, null, tup.Item2);
            }
        }
        /// <summary>
        /// 获取退款金额与积分
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <returns>Item1 退款金额 Item 退款积分</returns>
        private Tuple<double, double> GetBackPriceAndPoints(OrderDetail orderDetail, int backQuantity)
        {
            //判断是否时最后一笔
            bool isLast = false;
            double price = 0;
            double points = 0;
            if (backQuantity == orderDetail.Quantity - orderDetail.BackQuantity)
            {
                isLast = true;
            }
            price = isLast ? orderDetail.SubTotalPrice2 : Convert.ToDouble(Math.Floor(orderDetail.SubTotalPrice * backQuantity * 100 / orderDetail.Quantity) / 100);
            points = isLast ? orderDetail.SubTotalPoints2 : Convert.ToDouble(Math.Floor(orderDetail.SubTotalPoints * backQuantity / orderDetail.Quantity));
            return new Tuple<double, double>(price, points);
        }

        /// <summary>
        /// 退款申请的短信通知
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="userName"></param>
        /// <param name="orderNo"></param>
        /// <param name="orderReturnSmsTemplate"></param>
        public void SendByReturn(long mallID, long uid, string mobile, string userName, string orderNo, string orderReturnSmsTemplate)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(mobile))
                {
                    if (string.IsNullOrWhiteSpace(userName))
                    {
                        var orderUser = UserBusiness.GetInstance.GetByUID(uid, mallID);
                        if (orderUser != null)
                        {
                            userName = orderUser.GetName();
                        }
                    }
                    var smsTemplate = string.Format(orderReturnSmsTemplate, userName, orderNo);
                    SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
                    {
                        MallID = mallID,
                        Mobile = mobile,
                        Message = smsTemplate,
                        SmsSendType = SmsHelper.SmsSendType.Content
                    });
                }
            }
            catch (Exception ex) { }
        }
        #endregion

        /// <summary>
        /// 自提订单check退款数量
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="backCount"></param>
        /// <returns></returns>
        private Result CheckBackQuantity(Order order, OrderDetail orderDetail, int backCount)
        {
            var result = new Result();
            //交易未完成之前 自提订单 校验退款数量不能大于未核销数量
            if (order.DeliverType != DeliverType.StorePickup || order.OrderStatus == OrderStatus.Accomplished)
            {
                return result;
            }
            var pickUp = orderPickUpDetailRep.Get(o => o.OrderID == order.ID && o.OrderDetailID == orderDetail.ID);
            if (pickUp == null)
            {
                return result;
            }
            if (backCount > pickUp.Quantity - pickUp.PickUpQuantity)
            {
                result.Code = CodeEnum.Error;
                result.Message = "退款数量不能大于未核销数量";
            }
            return result;
        }

        /// <summary>
        /// 获取售后退款单自动驳回任务
        /// </summary>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public RefundAutoRejectTask GetOneAutoRejectTask(long returnOrderID)
        {
            return refundAutoRejectTaskRepository.Get(x => x.ReturnOrderID == returnOrderID && x.Status == Status.Normal, sortExp: r => r.ID, sortType: SortType.Descending);
        }

    }
}
