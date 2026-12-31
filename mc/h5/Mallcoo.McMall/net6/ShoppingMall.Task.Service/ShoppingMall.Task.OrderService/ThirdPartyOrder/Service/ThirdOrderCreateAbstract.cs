using Mc.HF.ContractModels;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Enum.other;
using ShoppingMall.General.GeneralService;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Response;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder.Service
{

    /// <summary>
    /// 第三方订单创建 抽象类
    /// </summary>
    public abstract class ThirdOrderCreateAbstract
    {

        #region 仓储
        protected ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        #endregion

        /// <summary>
        ///创阿基第三方订单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public abstract Task<JobResponse<string>> CreateOrder(ThirdPartyOrderBuyTask task);

        /// <summary>
        /// 更新任务以及第三方订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="tpOrderStatus"></param>
        /// <param name="tpOrderStatusMsg"></param>
        /// <param name="task"></param>
        /// <param name="orderBuyTaskStatus"></param>

        public void CompleteTask(Order order, ThirdPartyOrderStatus tpOrderStatus, ThirdPartyOrderBuyTask task, Enum.OrderBuyTaskStatus orderBuyTaskStatus, string msg)
        {
            ///最后一次执行时，设置订单状态
            if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed || (orderBuyTaskStatus == OrderBuyTaskStatus.Failed && task.ExcuteCount == 2))
            {
                if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed)
                {
                    order.OrderStatus = OrderStatus.Accepted;//全部支付成功后，订单状态为已受理
                }
                //设置订单状态
                order.ThirdPartyOrderStatus = tpOrderStatus;
                order.ThirdPartyOrderStatusMsg = msg;
                using (UnitOfWork work =new UnitOfWork())
                {
                    work.OrderRep.UpdateOrder(order.ID, order.OrderStatus, order.ThirdPartyOrderStatus, msg);

                    work.Save();
                }
              
            }

            //设置任务状态
            ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, orderBuyTaskStatus);
        }

        /// <summary>
        /// 自动退款
        /// </summary>
        /// <param name="orderDetails"></param>        
        public void AutoRefund(OrderDetail orderDetail)
        {
            var request = (new AutoRefundRequest()
            {
                MallID = orderDetail.MallID,
                ShopID = orderDetail.ShopID,
                UID = orderDetail.UID,
                UName = "系统自动退款",
                OrderID = orderDetail.OrderID,
                OrderDetailID = orderDetail.ID,
                BackQuantity = (int)orderDetail.Quantity,
                ReturnNote = "",
                ReturnReason = "第三方平台商品下单失败，已为您自动退款处理",
                IsForce = true,
                Timestamp = DateTime.UtcNow.ToString(),
            });
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
            try
            {
                //退款失败不做处理，交由商场通知用户退款
                var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);

            }
            catch (Exception e)
            {
            }

        }

        /// <summary>
        /// 添加售后单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="returnOrder"></param>
        /// <param name="returnOrderDetail"></param>
        /// <returns></returns>
        public virtual async Task<JobResponse<string>> CreateRefund(ThirdPartyAfsOrderTask task, ReturnOrder returnOrder, OrderDetail returnOrderDetail)
        {
            await System.Threading.Tasks.Task.CompletedTask;
            return JobResponse<string>.Bad("未实现");
        }

        #region 清结算中心相关

        protected virtual int CashPlatformID { get; }
        protected virtual int CashBusinessID { get; }

        protected virtual string ISPNOChengQuan { get; }

        /// <summary>
        /// 调用清结算中心资金预占用退还接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refID"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <param name="sumAmount"></param>
        /// <param name="preType"></param>
        /// <returns></returns>
        protected virtual async Task<ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse>> CallSettlementPre(long mallID, string refID, long uid, string userName, decimal sumAmount, PreType preType)
        {
            MallSettlementPreRequest preRequest = new MallSettlementPreRequest()
            {
                MallID = mallID,
                CashPlatformID = CashPlatformID,
                CashBusinessID = CashBusinessID,
                Ispno = ISPNOChengQuan,
                RefID = refID,
                PreType = preType,
                Amount = sumAmount * 100,
                OptionTime = DateTime.Now,
                CreatorID = uid,
                Creator = userName,
            };
            ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse> preResponse = await MallSettlementPreService.GetInstance.Execute(preRequest, mallID, refID);
            return preResponse;
        }


        /// <summary>
        /// 调用清结算中心资金预占用结果确认接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderNo"></param>
        /// <param name="tStatus"></param>
        /// <param name="preType"></param>
        /// <returns></returns>
        protected virtual async System.Threading.Tasks.Task CallSettlementEnsure(long mallID, string orderNo, TransactionStatus tStatus, PreType preType)
        {

            MallSettlementEnsureRequest ensureRequest = new MallSettlementEnsureRequest()
            {
                MallID = mallID,
                CashPlatformID = CashPlatformID,
                CashBusinessID = CashBusinessID,
                PreType = preType,
                RefID = orderNo,
                TransactionStatus = tStatus
            };
            await MallSettlementEnsureService.GetInstance.Execute(ensureRequest, mallID, orderNo);
        }
        #endregion


        public virtual async Task<ShoppingMall.ContractModel.ResponseModel> CancelOrRefund(Order order, OrderDetail orderDetail, OrderExpand orderExpand,string @operator= "订单创建任务")
        {

            if (order.DataSource == 0)
            {
                var res = ShoppingMall.Service.Client.APIClient.GetInstance.OrderCancel(new ContractModel.OrderModel.CancelOrderRequest
                {
                    MallID = order.MallID,
                    OrderTradeID = order.OrderTradeID,
                    Operator = @operator,
                    OperatorID = 1
                });
                if (res.Code == 1)
                {
                    //回滚占用的清结算中心资金池
                    await CallSettlementEnsure(order.MallID, order.OrderNo, TransactionStatus.RollBack, PreType.Use);
                    //添加消息池
                    AddMsgPool(order, orderDetail, orderExpand, 30);
                }
                return res;
            }
            var request = new AutoRefundRequest()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                UID = order.UID,
                UName = "充值失败",
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                BackQuantity = orderDetail.Quantity - orderDetail.BackQuantity,
                ReturnNote = "",
                ReturnReason = "充值失败，系统自动退款",
                IsForce = true,
                Timestamp = DateTime.UtcNow.ToString(),
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

            var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
            if (result.Code == 1) {
                //回滚占用的清结算中心资金池
                await CallSettlementEnsure(order.MallID, order.OrderNo, TransactionStatus.RollBack, PreType.Use);
            }
            return new ContractModel.ResponseModel
            {
                Code = result.Code,
                Message = result.Message
            };

        }



        /// <summary>
        ///指定订单状态变更添加消息池
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        public void AddMsgPool(Order order, OrderDetail orderDetail, OrderExpand orderExpand, int state)
        {
            if (order.ProductSource3TP != ProductSource3TP.JDJingXuan && order.ProductSource3TP != ProductSource3TP.ChengQuan)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(orderExpand.DownstreamOrderNo))
            {
                return;
            }
            var content = Newtonsoft.Json.JsonConvert.SerializeObject(new CQOrderMsgModel(orderExpand.DownstreamOrderNo, (int)orderDetail!.ProductPlatform, state));
            MsgPoolService.GetInstance.AddOrderMsg(SubMessageType.ORDER_RECHARGE_RESULT, orderExpand.DownstreamOrderNo, content, order.ProductSource3TP, order.MallID);
        }
    }
}
