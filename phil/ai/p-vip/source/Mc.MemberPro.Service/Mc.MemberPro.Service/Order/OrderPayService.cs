using Mc.Mall.Enum;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.ContractModel.Service.V1.Order;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Std;
using Mc.MemberPro.Entity.Taskz;

namespace Mc.MemberPro.Service
{
    /// <summary>
    /// 订单支付 service
    /// </summary>
    public class OrderPayService
    {
        #region 初始化
        /// <summary>
        /// 订单 - 异步仓储
        /// </summary>
        private readonly OrderRepositoryAsync OrderRepAsync;
        /// <summary>
        /// 订单资金流水 - 异步仓储
        /// </summary>
        private readonly OrderFundsRepositoryAsync OrderFundsRepAsync;
        /// <summary>
        /// 订单流水日志 - 异步仓储
        /// </summary>
        private readonly OrderFlowLogRepositoryAsync OFLogRepoAsync;
        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepAsync;
        /// <summary>
        /// 付费会员通知任务表
        /// </summary>
        private readonly MemberPlusNotifyTaskRepositoryAsync MemberPlusNotifyTaskRepAsync;
        /// <summary>
        /// 付费会员生命周期 - 异步仓储
        /// </summary>
        private readonly MemberPlusLifeCycleRepositoryAsync MemberPlusLifeCycleRepAsync;
        /// <summary>
        /// 付费会员发送消息任务表 - 异步仓储
        /// </summary>
        private readonly MemberPlusMessageTaskRepositoryAsync MemberPlusMessageTaskRepAsync;
        /// <summary>
        /// 付费会员配置表 - 异步仓储
        /// </summary>
        private readonly MemberPlusConfigRepositoryAsync MemberPlusConfigRepAsync;

        /// <summary>
        /// 限购次数记录-异步仓储
        /// </summary>
        private readonly SaleCountLimitsRecordRepositoryAsync SaleCountLimitsRecordRepoAsync;

        /// <summary>
        /// 总限购次数记录-异步仓储
        /// </summary>
        private readonly SumSaleLimitsRecordRepositoryAsync SumSaleLimitsRecordRepAsync;

        /// <summary>
        /// 订单领取限制数量变更记录表 - 异步仓储
        /// </summary>
        private readonly OrderLimitCountRecordRepositoryAsync OrderLimitCountRecordRepAsync;

        /// <summary>
        /// 兑换码明细
        /// </summary>
        private readonly RedeemCodeDetailRepoAsync RedeemCodeDetailRepoAsync;

        /// <summary>
        /// PriceSpec
        /// </summary>
        private readonly PriceSpecRepo PriceSpecRepo;

        /// <summary>
        /// 付费会员延迟生效任务表 仓储
        /// </summary>
        private readonly MemberDelayTakeEffectTaskRepositoryAsync MemberDelayTakeEffectTaskRepAsync;

        /// <summary>
        /// 退单表仓储
        /// </summary>
        private readonly OrderRefundRepository orderRefundRep;

        /// <summary>
        /// 券使用记录仓储
        /// </summary>
        private readonly CouponUseInfoRepo couponUseInfoRep;

        /// <summary>
        /// 券回顾任务表
        /// </summary>
        private readonly CouponRollbackTaskRepositoryAsync couponRollbackTaskRep;

        /// <summary>
        /// 高级配置
        /// </summary>
        private readonly IdCardAppConfigRepo idCardAppConfigRepo;

        private readonly MemberPlusNotifyDelayTaskRepositoryAsync mpnDelayTaskRep;


        public OrderPayService(OrderRepositoryAsync orderRepositoryAsync, OrderFundsRepositoryAsync orderFundsRepositoryAsync, OrderFlowLogRepositoryAsync orderFlowLogRepositoryAsync
            , MemberPlusRepositoryAsync memberPlusRepositoryAsync, MemberPlusNotifyTaskRepositoryAsync memberPlusNotifyTaskRepositoryAsync
            , MemberPlusLifeCycleRepositoryAsync memberPlusLifeCycleRepositoryAsync, MemberPlusMessageTaskRepositoryAsync memberPlusMessageTaskRepositoryAsync
            , MemberPlusConfigRepositoryAsync memberPlusConfigRepositoryAsync, SaleCountLimitsRecordRepositoryAsync saleCountLimitsRecordRepositoryAsync,
            SumSaleLimitsRecordRepositoryAsync sumSaleLimitsRecordRepositoryAsync, OrderLimitCountRecordRepositoryAsync orderLimitCountRecordRepositoryAsync
            , RedeemCodeDetailRepoAsync redeemCodeDetailRepoAsync, PriceSpecRepo priceSpecRepo, MemberDelayTakeEffectTaskRepositoryAsync memberDelayTakeEffectTaskRepositoryAsync
            , OrderRefundRepository orderRefundRepository, CouponUseInfoRepo couponUseInfoRepo, CouponRollbackTaskRepositoryAsync couponRollbackTaskRepositoryAsync
            , IdCardAppConfigRepo idCardAppConfigRepo, MemberPlusNotifyDelayTaskRepositoryAsync memberPlusNotifyDelayTaskRepositoryAsync)
        {
            this.OrderRepAsync = orderRepositoryAsync;
            this.OrderFundsRepAsync = orderFundsRepositoryAsync;
            this.OFLogRepoAsync = orderFlowLogRepositoryAsync;
            this.MemberPlusRepAsync = memberPlusRepositoryAsync;
            this.MemberPlusNotifyTaskRepAsync = memberPlusNotifyTaskRepositoryAsync;
            this.MemberPlusLifeCycleRepAsync = memberPlusLifeCycleRepositoryAsync;
            this.MemberPlusMessageTaskRepAsync = memberPlusMessageTaskRepositoryAsync;
            this.MemberPlusConfigRepAsync = memberPlusConfigRepositoryAsync;
            this.SaleCountLimitsRecordRepoAsync = saleCountLimitsRecordRepositoryAsync;
            this.SumSaleLimitsRecordRepAsync = sumSaleLimitsRecordRepositoryAsync;
            this.OrderLimitCountRecordRepAsync = orderLimitCountRecordRepositoryAsync;
            this.RedeemCodeDetailRepoAsync = redeemCodeDetailRepoAsync;
            this.PriceSpecRepo = priceSpecRepo;
            this.MemberDelayTakeEffectTaskRepAsync = memberDelayTakeEffectTaskRepositoryAsync;
            this.orderRefundRep = orderRefundRepository;
            this.couponUseInfoRep = couponUseInfoRepo;
            this.couponRollbackTaskRep = couponRollbackTaskRepositoryAsync;
            this.idCardAppConfigRepo = idCardAppConfigRepo;
            this.mpnDelayTaskRep = memberPlusNotifyDelayTaskRepositoryAsync;
        }
        #endregion

        #region 订单支付完成
        /// <summary>
        /// 订单支付完成
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Payed(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {
            ResponseModel response = new ResponseModel();
            PayType payType = (PayType)payNotify.PayChannel;

            DateTime nowTime = DateTime.Now;

            #region 基本数据获取及校验
            var checkPayDataResponse = await CheckPayData(payNotify);
            if (checkPayDataResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkPayDataResponse.Code;
                response.Message = checkPayDataResponse.Message;
                return response;
            }
            Order order = checkPayDataResponse.Data;
            #endregion

            order.CashType = payType;   //进入此回调，则肯定是有金额的支付

            #region 支付成功通知过来时，可能该订单已被定时任务取消
            var cancelResponse = await CancelRefund(order, nowTime);
            if (!cancelResponse.Data)
            {
                response.Code = cancelResponse.Code;
                response.Message = cancelResponse.Message;
                return response;
            }
            #endregion

            #region 订单实体处理及支付完成
            order.TransactionId = payNotify.TransactionId;
            order.OrderStatus = OrderStatus.Payed;
            order.PaymentTime = payNotify.PaymentTime;
            order.PayPrice = (double)payNotify.Amount;
            await OrderRepAsync.Payed(order);
            //保存订单资金流水
            await OrderFundsRecord(order.MallID, order.ID, order.OrderNo, order.TotalPrice, 0, order.PaymentType, order.CashType, TradePipelineType.Pay
                , DateTime.Now, "订单支付完成");
            //保存订单变更流水
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, ""
                , string.Format("支付完成回调，订单支付完成，订单状态：{0}", order.OrderStatus.GetDesc()), 0, "");
            #endregion

            //支付订单成功后，付费会员处理（生成付费会员/续费）
            await MemberProDispose(order);

            return response;
        }

        #region 支付订单成功后，付费会员处理
        /// <summary>
        /// 支付订单成功后，付费会员处理
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns>item1：付费会员实体，item2：付费会员操作类别</returns>
        public async Task MemberProDispose(Order order)
        {
            /**
             * 付费会员处理逻辑说明
             * 1. 获取该用户在改商场下的付费会员，若没有，则创建，若有，则修改
             * 2. 若付费会员“已过期”，则将其改为“生效中”
             */
            MemberPlus memberPlus = await MemberPlusRepAsync.GetUseByUID(order.MallID, order.UserID);

            bool isRedeeming = order.BuyTheWayType == BuyTheWayType.CDKey ? true : false;//判断是否兑换码兑换码
            string logStartWith = isRedeeming ? "兑换码兑换完成" : "支付完成回调";

            #region 切换卡级时，失效历史订单
            await CloseHistoryWhenExchangeCard(order, memberPlus, order.OperateType);
            #endregion

            #region 付费会员实体处理
            memberPlus = GetMemberPlusEntity(order, memberPlus);
            #endregion

            #region 付费会员 生效时间 和 过期时间 以及变更类型 处理
            MemberPlusOperateType operateType = await GetOperateType(order, memberPlus);
            #endregion

            //保存订单变更流水
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, "", string.Format("{0}，付费会员{1}完成", logStartWith, operateType.GetDesc()), 0, "");


            #region 支付成功完成，限购次数记录+1
            PriceSpec sku = await PriceSpecRepo.GetAsync(A => A.MallID == order.MallID && A.ID == order.SkuID);
            if (sku.SaleCountLimit > 0)//有限购次数配置的规格，支付完成时，限购次数记录+1
            {
                await SaleCountLimitsRecordRepoAsync.Add(order.MallID, order.SkuID, order.UserID);
                await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, "", string.Format("{0}，每人限购次数记录加1", logStartWith), 0, "");
            }
            if (sku.SumSaleLimit > 0)
            {
                //此处只做日志记录，实际+1操作在下单时就做好了
                await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, "", string.Format("{0}，总限购次数记录加1", logStartWith), 0, "");
            }
            #endregion

            //付费会员后续逻辑处理
            await MmeberPlusFollowUpHandle(order, memberPlus, operateType);
        }

        /// <summary>
        /// 付费会员后续逻辑处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlus"></param>
        /// <param name="operateType"></param>
        /// <returns></returns>
        private async Task MmeberPlusFollowUpHandle(Order order, MemberPlus memberPlus, MemberPlusOperateType operateType)
        {
            //记录付费会员生命周期
            await MemberPlusLifeCycleAdd(memberPlus, operateType);

            //如果当前处于未生效状态，则需要延迟处理生效时的逻辑（实际生效时再处理）
            if (memberPlus.MemberPlusStatus == MemberPlusStatus.Un_Effect)
            {
                //支付订单成功后，付费会员处理（生成付费会员/续费）
                await HandleDelay(order, memberPlus.ID, operateType);
            }
            else
            {
                //付费会员立即生效
                await HandleNow(order, memberPlus, operateType);
            }
        }

        /// <summary>
        /// 付费会员立即生效
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlus"></param>
        /// <param name="operateType"></param>
        /// <returns></returns>
        private async Task HandleNow(Order order, MemberPlus memberPlus, MemberPlusOperateType operateType)
        {
            //增加付费会员状态变更通知任务
            await MemberProNotifyTask(order, memberPlus.ID, operateType, operateType.GetDesc());

            //增加付费会员 购买/续费/激活 消息通知任务
            await MemberPlusMessageTaskAdd(memberPlus, order, operateType);
        }



        /// <summary>
        /// 付费会员 生效时间 和 过期时间 以及变更类型 处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlus"></param>
        /// <returns></returns>
        private async Task<MemberPlusOperateType> GetOperateType(Order order, MemberPlus memberPlus)
        {
            long oldCardLevelID = memberPlus.CardLevelID;
            memberPlus.CardLevelID = order.CardLevelID;

            MemberPlusOperateType operateType;
            if (memberPlus.ID <= 0)
            {
                operateType = MemberPlusOperateType.Pay;
                await MemberPlusRepAsync.Add(memberPlus);//初次购买
            }
            else
            {
                if (memberPlus.EnableTime.ToShortDateString() == order.EnableTime.ToShortDateString())
                {
                    operateType = MemberPlusOperateType.Activate;//激活
                }
                else
                {
                    if (oldCardLevelID != order.CardLevelID)
                    {
                        operateType = MemberPlusOperateType.ExchangeCardLevel;//切换卡级
                    }
                    else
                    {
                        operateType = MemberPlusOperateType.Renew;//续费
                    }
                }

                //续费
                await MemberPlusRepAsync.Renew(memberPlus);
            }

            return operateType;
        }

        /// <summary>
        /// 付费会员实体处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlus"></param>
        /// <returns></returns>
        private MemberPlus GetMemberPlusEntity(Order order, MemberPlus memberPlus)
        {
            if (memberPlus == null) //购买
            {
                memberPlus = new MemberPlus()
                {
                    MallID = order.MallID,
                    UserID = order.UserID,
                    NickName = order.NickName,
                    Mobile = order.Mobile,
                    CardNo = order.CardNo,
                    IDNumber = order.IDNumber,
                    RealName = order.RealName,
                    FirstBuyTime = order.CreateTime,
                    CreatorID = order.CreatorID,
                    Creator = order.Creator,
                    CardLevelID = order.CardLevelID
                };
            }
            else  //续费
            {
                memberPlus.UpdatorID = order.CreatorID;
                memberPlus.Updator = order.Creator;
                memberPlus.UpdateTime = DateTime.Now;

                if (!string.IsNullOrWhiteSpace(order.IDNumber))
                {
                    memberPlus.IDNumber = order.IDNumber;
                }
                if (!string.IsNullOrWhiteSpace(order.RealName))
                {
                    memberPlus.RealName = order.RealName;
                }
            }

            //付费会员状态
            GetMemberPlusStatus(order, memberPlus);

            return memberPlus;
        }

        /// <summary>
        /// 获取付费会员状态
        /// </summary>
        /// <param name="order">订单</param>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        private void GetMemberPlusStatus(Order order, MemberPlus memberPlus)
        {
            //无论哪种情况，付费会员的过期时间一定是当前订单的过期时间（当前订单在下单时会算好有效期）
            memberPlus.ExpireTime = order.ExpireTime;

            //固定有效期，则付费会员的生效时间一定就是当前订单的生效时间
            if (order.IndateType == IndateType.Fixed)
            {
                memberPlus.EnableTime = order.EnableTime;
            }
            else
            {
                //如果当前是新付费会员或者已经处于过期或失效状态，则需要使用当前订单对应的生效开始时间
                if (memberPlus.ID <= 0 || memberPlus.MemberPlusStatus == MemberPlusStatus.Lost_Effect
                    || memberPlus.MemberPlusStatus == MemberPlusStatus.Expire)
                {
                    memberPlus.EnableTime = order.EnableTime;
                }
            }

            //1. 还没到生效时间时，则是未生效
            if (order.IndateType == IndateType.Fixed && order.FixedDateBegin > DateTime.Now)
            {
                memberPlus.MemberPlusStatus = MemberPlusStatus.Un_Effect;
                return;
            }

            //2. 否则购买成功后肯定处于 生效状态
            memberPlus.MemberPlusStatus = MemberPlusStatus.Take_Effect;
        }
        #endregion

        #region 订单是否被取消判断及后续处理
        /// <summary>
        /// 订单是否被取消判断及后续处理
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> CancelRefund(Order order, DateTime nowTime)
        {
            //Data：是否需要接着执行下面的流程（true：需要接着执行，false：不需要，直接返回）
            ResponseModel<bool> response = new ResponseModel<bool>();

            //不需要退款
            if (order.OrderStatus != OrderStatus.System_Close && order.OrderStatus != OrderStatus.User_Close)
            {
                response.Data = true;
                return response;
            }

            response.Data = false;

            //保存订单变更流水
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, ""
                , string.Format("支付完成回调，做自动退款操作，订单状态：{0}", order.OrderStatus.GetDesc()), 0, "");

            #region 创建退款单
            var refundRequest = new Mc.PayCenter.Protocol.Std.RefundRequest()
            {
                RefundNo = order.OrderNo + "_1",
                OrderNo = order.OrderNo,
                Amount = (decimal)order.TotalPrice,
                OperatorUserId = order.UserID,
                OperatorName = order.NickName,
                RefundDes = String.Format("订单（{0}）处于{1}状态，做自动退款处理", order.OrderNo, order.OrderStatus.GetDesc())
            };
            var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(refundRequest);
            if (refundResponse.Code != CodeEnum.Success.GetValue())
            {
                //如果失败了，重复调用一次
                refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(refundRequest);
                if (refundResponse.Code != CodeEnum.Success.GetValue())
                {
                    response.Code = refundResponse.Code;
                    response.Message = refundResponse.Message;
                }
            }
            #endregion

            //保存订单变更流水
            await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, Newtonsoft.Json.JsonConvert.SerializeObject(refundResponse)
                , string.Format("支付完成回调，退款单创建完成，订单状态：{0}", order.OrderStatus.GetDesc()), 0, "");

            #region 保存自动退款的订单流水记录
            if (refundResponse.Code == CodeEnum.Success.GetValue())
            {
                //此处创建退款单成功就当作是自动退款成功了，因为付费会员没有退款流程，简单写法
                await OrderFundsRecord(order.MallID, order.ID, order.OrderNo, order.TotalPrice, 0, order.PaymentType, order.CashType, TradePipelineType.Auto_Refund
                    , nowTime, refundRequest.RefundDes);
            }
            #endregion

            return response;
        }
        #endregion

        #region 获取并校验订单数据
        /// <summary>
        /// 获取并校验订单数据
        /// </summary>
        /// <param name="payNotify">支付通知实体</param>
        /// <returns></returns>
        public async Task<ResponseModel<Order>> CheckPayData(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {
            ResponseModel<Order> response = new ResponseModel<Order>();

            Order order = await OrderRepAsync.GetByOrderNo(payNotify.OrderNo);
            if (order == null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "未找到对应订单";
                return response;
            }
            //防止支付金额遭篡改，所以在此处比对金额
            if (order.TotalPrice != (double)payNotify.Amount)
            {
                //保存订单变更流水
                await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, ""
                    , string.Format("支付完成回调，订单处理异常！原因：支付金额非法（订单金额：{0}，支付金额：{1}）", order.TotalPrice, payNotify.Amount), 0, "");
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "订单处理异常！原因：支付金额非法";
                return response;
            }
            //重复通知处理
            if (order.OrderStatus == OrderStatus.Payed)
            {
                //保存订单变更流水
                await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Pay, ""
                    , string.Format("支付完成回调，订单处理异常！原因：订单当前处于“{0}”状态，无法做支付完成操作", order.OrderStatus.GetDesc()), 0, "");
                response.Code = CodeEnum.DataIsError.GetValue();
                response.Message = string.Format("订单当前处于“{0}”状态，无法做支付完成操作", order.OrderStatus.GetDesc());
                return response;
            }
            response.Data = order;

            return response;
        }
        #endregion

        /// <summary>
        /// 切换卡级时，失效历史订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="memberPlus"></param>
        /// <param name="operateType"></param>
        /// <returns></returns>
        private async Task CloseHistoryWhenExchangeCard(Order order, MemberPlus memberPlus, MemberPlusOperateType operateType)
        {
            //仅当切换卡级时，会失效历史订单
            if (operateType != MemberPlusOperateType.ExchangeCardLevel)
            {
                return;
            }

            //作废所有付费会员生效期间内 的有效订单
            await OrderInvalid(order, memberPlus.EnableTime, "切换卡级失效", "切换卡级，该订单已失效");
        }

        #endregion

        #region 作废指定用户下，所以完成且还未失效的订单
        /// <summary>
        /// 作废指定用户下，所以完成且还未失效的订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlusEnableTime"></param>
        /// <param name="orderComment"></param>
        /// <param name="recordDesc"></param>
        /// <returns></returns>
        private async Task OrderInvalid(Order order, DateTime memberPlusEnableTime, string orderComment, string recordDesc)
        {
            //获取所有付费会员生效期间内 的有效订单
            var unClosedOrders = await OrderRepAsync.GetListByUIDAndOrderTime(order.MallID, order.UserID, memberPlusEnableTime);

            foreach (var item in unClosedOrders)
            {
                if (item.ID != order.ID)
                {
                    //失效订单
                    await OrderRepAsync.CloseInvalidOrder(item.ID, orderComment);

                    //保存订单处理流水
                    await OrderFlowLogRecord(item.MallID, item.ID, OrderOperateType.System_Close_Order, "", recordDesc, item.UserID, item.NickName);
                }
            }
        }
        #endregion

        #region 兑换码，支付金额为0的订单完成

        /// <summary>
        /// 兑换码，支付金额为0的订单完成
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Released(ReleasedRequest request)
        {
            ResponseModel response = new ResponseModel();

            Order order = await OrderRepAsync.GetByOrderId(request.OrderID);

            if (order == null)
            {
                response.Code = CodeEnum.DataIsNull.GetValue();
                response.Message = "订单" + request.OrderID + "未找到";
                return response;
            }

            //处理兑换码订单
            if (order != null && order.BuyTheWayType == BuyTheWayType.CDKey)
            {
                //更新兑换码明细
                RedeemCodeDetail codeDetail = await RedeemCodeDetailRepoAsync.CompleteRedeem(order.RedeemCodeDetailID, order.UserID, order.CardNo, order.Mobile);

                //兑换码更新失败
                if (codeDetail == null)
                {
                    response.Code = CodeEnum.ReleasedFailed.GetValue();
                    response.Message = CodeEnum.ReleasedFailed.GetDesc();
                    return response;
                }

                //兑换成功后，付费会员处理（生成付费会员/续费）
                await MemberProDispose(order);

                //保存订单变更流水
                await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Create, "", string.Format("兑换码兑换完成，订单处理状态：{0}，订单状态：{1}", order.OrderProcessStatus, order.OrderStatus.GetDesc()), 0, "");
            }
            //处理因切换卡级时，剩余补偿金额小于等于0时的免费订单
            else if (order != null && order.TotalPrice <= 0 && order.BuyTheWayType == BuyTheWayType.OnLine_Pay)
            {
                //付费会员处理（生成付费会员/续费）
                await MemberProDispose(order);

                //保存订单变更流水
                await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.Order_Create, "", string.Format("支付完成回调，订单处理状态：{0}，订单状态：{1}", order.OrderProcessStatus, order.OrderStatus.GetDesc()), 0, "");
            }


            return response;
        }
        #endregion

        #region 付费会员延迟生效处理
        /// <summary>
        /// 付费会员延迟生效处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlusID"></param>
        /// <param name="operateType"></param>
        /// <returns></returns>
        private async Task HandleDelay(Order order, long memberPlusID, MemberPlusOperateType operateType)
        {
            //作废用户下其它已完成且未过期的所有订单
            await OrderInvalid(order, DateTime.Now, "固定延迟失效", "有效期切换为固定时间，该订单已失效");

            //删除之前的付费会员延迟任务（防止多次购买固定时间后会有多个延迟任务在等待执行）
            await MemberDelayTakeEffectTaskRepAsync.FinishByMemberPlus(memberPlusID);

            //新增一条付费会员延迟处理任务
            await AddMemberDelayTask(order, memberPlusID, operateType);

            //真实失效了才会去发过期消息
            if (operateType != MemberPlusOperateType.Pay && operateType != MemberPlusOperateType.Activate)
            {
                //增加付费会员状态变更通知任务（已过期）
                await MemberProNotifyTask(order, memberPlusID, MemberPlusOperateType.Expire, MemberPlusOperateType.Expire.GetDesc());
            }
        }


        /// <summary>
        /// 新增一条付费会员延迟处理任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlusID"></param>
        /// <param name="operateType"></param>
        /// <returns></returns>
        private async Task AddMemberDelayTask(Order order, long memberPlusID, MemberPlusOperateType operateType)
        {
            MemberDelayTakeEffectTask task = new MemberDelayTakeEffectTask()
            {
                MallID = order.MallID,
                MemberPlusEnableTime = order.EnableTime,
                OperateType = operateType,
                OrderID = order.ID,
                MemberPlusID = memberPlusID,
                UserID = order.UserID,
                Count = 0,
                Finish = false,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            await MemberDelayTakeEffectTaskRepAsync.Add(task);
        }
        #endregion

        #region 批量关闭指定的待支付订单
        /// <summary>
        /// 批量关闭指定的待支付订单
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<ResponseModel> BulkCloseExpiredOrders(BCExpiredOrdersRequest request)
        {
            ResponseModel response = new ResponseModel();

            foreach (var orderID in request.OrderIDs)
            {

                Order order = await OrderRepAsync.GetByOrderId(orderID);

                //仅处理未支付订单
                if (order != null && order.OrderStatus == OrderStatus.Unpay)
                {
                    //1. 关闭待支付订单
                    await OrderRepAsync.OrderExpire(orderID, request.Comment);

                    //限购次数表回滚
                    await RestoreGetCount(orderID);

                    ////2. 限购次数表Count-1
                    //await SaleCountLimitsRecordRepoAsync.Reduce(order.MallID, order.SkuID, order.UserID);

                    //支付使用券优惠回滚
                    await CreateRollbackCouponTask(order);

                    //3. 保存订单变更流水
                    await OrderFlowLogRecord(order.MallID, order.ID, OrderOperateType.System_Close_Order, ""
                        , "订单超时未支付，关闭订单，订单状态：订单关闭", 0, "系统自动关闭");
                }
            }

            return response;
        }

        /// <summary>
        /// 限购次数表回滚
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <returns></returns>
        private async Task RestoreGetCount(long orderID)
        {
            OrderLimitCountRecord orderLimitRecord = await OrderLimitCountRecordRepAsync.GetByID(orderID);
            if (orderLimitRecord == null)
            {
                //表示此订单没有做过领取数量记录
                return;
            }
            if (orderLimitRecord.SSLCRID > 0)
            {
                await SumSaleLimitsRecordRepAsync.RestoreCount(orderLimitRecord.SSLCRID, -1);
            }

            await OrderLimitCountRecordRepAsync.DeleteByID(orderID);
        }

        /// <summary>
        /// 支付使用券优惠回滚
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task CreateRollbackCouponTask(Order order)
        {
            var couponUseInfo = await couponUseInfoRep.GetAsync(x => x.MallID == order.MallID && x.UID == order.UserID && x.OrderNo == order.OrderNo);
            if (couponUseInfo != null && couponUseInfo.ID > 0)
            {
                var task = new CouponRollbackTask();
                task.MallID = order.MallID;
                task.UserID = order.UserID;
                task.OrderNo = order.OrderNo;
                task.Timce = 0;
                await couponRollbackTaskRep.Add(task);
            }
        }

        #endregion

        #region 私有方法

        #region 新增订单变更流水记录
        /// <summary>
        /// 新增订单创建流水记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="orderOperateType">订单操作类别</param>
        /// <param name="responseMsg">接口返回描述</param>
        /// <param name="desc">备注</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人姓名</param>
        /// <returns></returns>
        private async Task OrderFlowLogRecord(long mallID, long orderID, OrderOperateType orderOperateType, string responseMsg, string desc
            , long operateID, string operateName)
        {
            OrderFlowLog orderFlowLog = new OrderFlowLog()
            {
                MallID = mallID,
                OrderID = orderID,
                FlowLogType = FlowLogType.Order,
                OrderOperateType = orderOperateType,
                ResponseMsg = responseMsg,
                Desc = desc,
                OperateID = operateID,
                OperateName = operateName
            };
            await OFLogRepoAsync.Add(orderFlowLog);
        }

        /// <summary>
        /// 新增一条退单流水日志
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="refundNo"></param>
        /// <param name="operateType"></param>
        /// <param name="responseMsg"></param>
        /// <param name="desc"></param>
        /// <param name="operateId"></param>
        /// <param name="operateName"></param>
        /// <returns></returns>
        public async Task AddRefund(long mallID, long orderID, string refundNo, OrderOperateType operateType
            , string responseMsg, string desc, long operateId, string operateName)
        {
            OrderFlowLog log = new OrderFlowLog()
            {
                MallID = mallID,
                OrderID = orderID,
                RefundNo = refundNo,
                FlowLogType = FlowLogType.OrderRefund,
                OrderOperateType = operateType,
                ResponseMsg = responseMsg,
                Desc = desc,
                OperateID = operateId,
                OperateName = operateName,
                OperateTime = DateTime.Now

            };

            await OFLogRepoAsync.Add(log);
        }
        #endregion

        #region 新增订单资金流水记录
        /// <summary>
        /// 新增订单资金流水记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="orderNo">订单编号</param>
        /// <param name="totalPrice">总金额</param>
        /// <param name="totalPoint">总积分</param>
        /// <param name="paymentType">订单支付方式</param>
        /// <param name="cashType">现金支付方式</param>
        /// <param name="tradePipelineType">流水类别</param>
        /// <param name="updateTime">流水时间</param>
        /// <param name="desc">备注</param>
        /// <returns></returns>
        private async Task OrderFundsRecord(long mallID, long orderID, string orderNo, double totalPrice, double totalPoint, PaymentType paymentType
            , PayType? cashType, TradePipelineType tradePipelineType, DateTime updateTime, string desc)
        {
            OrderFunds orderFunds = new OrderFunds()
            {
                MallID = mallID,
                OrderID = orderID,
                OrderNo = orderNo,
                TotalPrice = totalPrice,
                TotalPoint = totalPoint,
                PaymentType = paymentType,
                CashType = cashType,
                TradePipelineType = tradePipelineType,
                UpdateTime = updateTime,
                Desc = desc
            };
            await OrderFundsRepAsync.Add(orderFunds);
        }
        #endregion

        #region 新增付费会员变更通知任务记录
        /// <summary>
        /// 新增一条付费会员通知任务
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="memberPlusID">付费会员主键ID</param>
        /// <param name="operateType">操作类型</param>
        /// <param name="desc">变更描述</param>
        /// <returns></returns>
        private async Task MemberProNotifyTask(Order order, long memberPlusID, MemberPlusOperateType operateType, string desc)
        {
            //续费是否要延迟发放
            bool delayRenewInform = await GetDelayRenewInform(order.MallID);

            MemberPlusNotifyTask memberProNotifyTask = new MemberPlusNotifyTask()
            {
                MallID = order.MallID,
                MemberPlusID = memberPlusID,
                OperateType = operateType,
                Desc = desc
            };
            //续费延迟发放
            if (operateType == MemberPlusOperateType.Renew && delayRenewInform)
            {
                await AddDelayTask(order, memberPlusID, memberProNotifyTask);
            }
            else
            {
                await MemberPlusNotifyTaskRepAsync.Add(memberProNotifyTask);
            }
        }

        /// <summary>
        /// 添加延迟任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="memberPlusID"></param>
        /// <param name="memberProNotifyTask"></param>
        /// <returns></returns>
        private async Task AddDelayTask(Order order, long memberPlusID, MemberPlusNotifyTask memberProNotifyTask)
        {
            MemberPlusNotifyDelayTask mpndTask = new MemberPlusNotifyDelayTask()
            {
                MallID = order.MallID,
                MemberPlusID = memberPlusID,
                OrderID = order.ID,
                NotifyTime = order.EnableTime,
                IsSuccess = false,
                NotifyTask = memberProNotifyTask,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Desc = "续费延迟发放"
            };
            await mpnDelayTaskRep.Add(mpndTask);
        }

        /// <summary>
        /// 判断是否开启了续费延迟通知任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<bool> GetDelayRenewInform(long mallID)
        {
            IdCardAppConfig idCardAppConfig = await idCardAppConfigRepo.GetConfigByMall(mallID);
            bool delayRenewInform = false;
            if (idCardAppConfig != null)
            {
                delayRenewInform = idCardAppConfig.DelayRenewInform;
            }

            return delayRenewInform;
        }
        #endregion

        #region 新增付费会员生命周期记录
        /// <summary>
        /// 新增付费会员生命周期记录
        /// </summary>
        /// <param name="memberPlus">付费会员实体表</param>
        /// <param name="operateType">付费会员操作类别</param>
        /// <returns></returns>
        private async Task MemberPlusLifeCycleAdd(MemberPlus memberPlus, MemberPlusOperateType operateType)
        {
            MemberPlusLifeCycle memberPlusLifeCycle = new MemberPlusLifeCycle()
            {
                MallID = memberPlus.MallID,
                MemberPlusID = memberPlus.ID,
                OperateID = memberPlus.UpdatorID,
                OperateName = memberPlus.Updator,
                OperateTime = memberPlus.UpdateTime,
                Desc = string.Format("付费会员{0}", operateType.GetDesc()),
                MemberPlusOperateType = operateType
            };
            await MemberPlusLifeCycleRepAsync.Add(memberPlusLifeCycle);
        }
        #endregion

        #region 新增付费会员消息通知任务
        /// <summary>
        /// 新增付费会员消息通知任务
        /// </summary>
        /// <param name="memberPlus">付费会员实体</param>
        /// <param name="order">购买订单实体</param>
        /// <param name="operateType">付费会员操作类别</param>
        /// <returns></returns>
        private async Task MemberPlusMessageTaskAdd(MemberPlus memberPlus, Order order, MemberPlusOperateType operateType)
        {
            var memberPlusConfig = await MemberPlusConfigRepAsync.GetByMallID(memberPlus.MallID);
            if (memberPlusConfig == null) { return; }

            MemberPlusMessageTask memberPlusMessageTask = new MemberPlusMessageTask()
            {
                MemberPlusID = memberPlus.ID,
                MallID = memberPlus.MallID,
                UserID = memberPlus.UserID,
                MemberPlusName = memberPlusConfig.Title,
                OperateType = operateType,
                OrderID = order.ID,
                OrderEnableTime = order.EnableTime,
                MemberPlusExpireTime = memberPlus.ExpireTime
            };

            await MemberPlusMessageTaskRepAsync.Add(memberPlusMessageTask);
        }
        #endregion

        #endregion

        #region 付费会员延迟生效
        /// <summary>
        /// 付费会员延迟生效
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> MemberPlusTakeEffect(MemberPlusTakeEffectRequest request)
        {
            ResponseModel response = new ResponseModel();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.MemberPlusID <= 0 || request.OrderID <= 0 || request.OperateType <= 0)
            {
                return response.SetResponse(CodeEnum.ParamsError);
            }
            #endregion

            //将指定付费会员置为生效
            MemberPlus memberPlus = await MemberPlusRepAsync.TakeEffect(request.MallID, request.UserID, request.MemberPlusID);
            if (memberPlus == null)
            {
                return response.SetResponse(CodeEnum.Success, "未找到对应付费会员");
            }

            //处理生效后的后续逻辑
            Order order = await OrderRepAsync.GetByOrderId(request.OrderID);
            await HandleNow(order, memberPlus, request.OperateType);

            //记录付费会员生命周期
            await MemberPlusLifeCycleAdd(memberPlus, MemberPlusOperateType.Activate);

            return response;
        }
        #endregion


        #region 退单回调完成
        /// <summary>
        /// 退单回调完成
        /// </summary>
        /// <param name="refundNotify">退款回调通知实体</param>
        /// <returns></returns>
        public async Task<ResponseModel> Refund(AppRefundNotify refundNotify)
        {
            #region 入参以及基础数据校验
            ResponseModel<OrderRefund> checkResult = await CheckRefundRequest(refundNotify);
            if (checkResult.Code != CodeEnum.Success.GetValue())
            {
                return new ResponseModel() { Code = checkResult.Code, Message = checkResult.Message };
            }
            OrderRefund refund = checkResult.Data;
            #endregion

            string requestJson = Newtonsoft.Json.JsonConvert.SerializeObject(refundNotify);

            if (refundNotify.Success)
            {
                //将退单标记为退款完成
                await orderRefundRep.RefundSuccess(refund.ID, refundNotify.TransactionId, refundNotify.RefundTime);
                await OrderRepAsync.Refund(refund.OrderID, RefundState.Success);
                await AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Operate, requestJson, "退单回调成功", refund.CreatorID, refund.Creator);
            }
            else
            {
                //将退单标记为退款失败
                await orderRefundRep.RefundFail(refund.ID, refundNotify.TransactionId, refundNotify.ErrMsg);
                await OrderRepAsync.Refund(refund.OrderID, RefundState.Fail);
                await AddRefund(refund.MallID, refund.OrderID, refund.ID, OrderOperateType.Refund_Operate, requestJson, $"退单回调失败，失败原因：{refundNotify.ErrMsg}", refund.CreatorID, refund.Creator);
            }

            return new ResponseModel();
        }

        /// <summary>
        /// 退单回调入参和基础数据校验
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <returns></returns>
        private async Task<ResponseModel<OrderRefund>> CheckRefundRequest(AppRefundNotify refundNotify)
        {
            //入参基础校验
            if (refundNotify == null || string.IsNullOrWhiteSpace(refundNotify.RefundNo))
            {
                return new ResponseModel<OrderRefund>() { Code = CodeEnum.ParamsError.GetValue(), Message = CodeEnum.ParamsError.GetDesc() };
            }

            //获取对应退单并做校验
            OrderRefund refund = await orderRefundRep.GetByRefundNotify(refundNotify.RefundNo);
            if (refund == null)
            {
                return new ResponseModel<OrderRefund>() { Code = CodeEnum.ParamsError.GetValue(), Message = "未找到对应退款单" };
            }
            if (refund.RefundState == RefundState.Success)
            {
                return new ResponseModel<OrderRefund>() { Code = CodeEnum.DataIsError.GetValue(), Message = $"退款单已处于 {refund.RefundState.GetDesc()} ，无法处理此退款通知" };
            }

            return new ResponseModel<OrderRefund>() { Data = refund };
        }
        #endregion
    }
}
