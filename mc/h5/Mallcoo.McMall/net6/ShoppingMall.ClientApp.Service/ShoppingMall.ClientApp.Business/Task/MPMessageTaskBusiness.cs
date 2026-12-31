using Mc.CouponCenter.Enum;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class MPMessageTaskBusiness
    {
        #region GetInstance

        private static Lazy<MPMessageTaskBusiness> _instance = new Lazy<MPMessageTaskBusiness>(() => new MPMessageTaskBusiness());
        public static MPMessageTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region init
        /// <summary>
        /// 商户微信模板消息推送任务
        /// </summary>
        MPMessageTaskRepository mpMessageTaskRep => RepositoryContainer.Resolve<MPMessageTaskRepository>();
        #endregion
        /// <summary>
        /// 订单消息任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        public void SetMPMessageTaskForOrder(Order order, List<OrderDetail> orderDetails)
        {
            var productNames = orderDetails.Select(o => o.ProductName).Distinct().ToList();
            var msg = new ShoppingMall.ContractModel.Message.Mg.OrderMessageMv
            {
                OrderAmount = Web.Util.ProductHelper.GetPriceDesc(order.TotalPrice, order.TotalPoints),
                OrderNo = order.OrderNo,
                OrderId=order.ID,
                PayTime = order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                PayStatus = "支付成功",
                ProductName = productNames.Count <= 3 ? string.Join(",", productNames) : (string.Join(",", productNames.Take(3).ToList()) + "等"),
                Remark = order.ClientRemark,
                Title = "",
            };

            mpMessageTaskRep.Insert(new MPMessageTask
            {
                MallID = order.SourceMallID > 0 ? order.SourceMallID : order.MallID,
                ShopID = order.SourceShopID > 0 ? order.SourceShopID : order.ShopID,
                TemplateMsgType = MPMessageType.Order,
                JsonStr = JsonConvert.SerializeObject(msg)
            });
        }

        /// <summary>
        /// 退款或售后消息任务
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="orderDetails"></param>
        public void SetMPMessageTaskForReturn(ReturnOrder returnOrder, OrderDetail orderDetail)
        {
            var msg = new ShoppingMall.ContractModel.Message.Mg.ReturnOrderMessageMv
            {
                AftersaleType = returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct ? "售后申请" : "退款申请",
                OrderNo = returnOrder.OrderNo,
                ApplyTime = returnOrder.ApplyReturnTime.ToString("yyyy-MM-dd HH:mm:ss"),
                ReturnOrderId = returnOrder.ID,
                orderId=returnOrder.OrderID,
                ProductName = orderDetail.ProductName,
                Remark=returnOrder.ReturnNote,
                Title = "",
            };

            mpMessageTaskRep.Insert(new MPMessageTask
            {
                MallID = returnOrder.SourceMallID > 0 ? returnOrder.SourceMallID : returnOrder.MallID,
                ShopID = returnOrder.SourceShopID > 0 ? returnOrder.SourceShopID : returnOrder.ShopID,
                TemplateMsgType = returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct ? MPMessageType.AfterSale : MPMessageType.Return,
                JsonStr = JsonConvert.SerializeObject(msg)
            });
        }
    }
}
