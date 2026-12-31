using Mc.HF.ContractModels;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Inventory.Model;
using ShoppingMall.Task.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder.Service
{

    /// <summary>
    /// 第三方订单创建 抽象类
    /// </summary>
    public abstract class ThirdOrderCreateAbstract
    {

        #region 仓储
        protected ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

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

        public void CompleteTask(UnitOfWork work, Order order, ThirdPartyOrderStatus tpOrderStatus, ThirdPartyOrderBuyTask task, Enum.OrderBuyTaskStatus orderBuyTaskStatus, string msg)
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
                work.OrderRep.UpdateOrder(order.ID, order.OrderStatus, order.ThirdPartyOrderStatus, msg);

                work.Save();
            }

            //设置任务状态
            ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, orderBuyTaskStatus);
        }

        /// <summary>
        /// 自动退款
        /// </summary>
        /// <param name="orderDetails"></param>        
        public  void AutoRefund(OrderDetail orderDetail)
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

    }
}
