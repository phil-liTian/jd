using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.OrderEvent.MqBody;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ShoppingMall.Task.OrderService.OrderEvent
{
    /// <summary>
    /// 卓悦 订单支付成功消息推送
    /// </summary>
    public class INJOYOrderPaidEventService
    {
        #region GetInstance
        private static Lazy<INJOYOrderPaidEventService> _lazy = new Lazy<INJOYOrderPaidEventService>(() => { return new INJOYOrderPaidEventService(); });
        public static INJOYOrderPaidEventService GetInstance => _lazy.Value;
        private INJOYOrderPaidEventService() { }
        #endregion

        private static INJOYOrderPaidTaskRepository orderPaidTaskRep => RepositoryContainer.Resolve<INJOYOrderPaidTaskRepository>();

        private static OrderTradeExpandRepository orderTradeExpandRep=> RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        private int LIMIT = 5;
        private int MAX_EXECUTE = 3;
        private static readonly string _EXCHANGE = WebConfig.RabbitMq_ShoppingMall_Exchange;
        private static readonly string _ROUTEKEY = "shoppingMall.injoy.orderPaid";

        /// <summary>
        /// 任务执行
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job() {
            var tasks= orderPaidTaskRep.GetList(LIMIT, MAX_EXECUTE);
            if (tasks.Count == 0) {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var orderTradeIds= tasks.Select(x=>x.OrderTradeID).ToList();
            var orderTradeExpandList = orderTradeExpandRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID));
            List<Order> orderList = new List<Order>();
            using (UnitOfWork work=new UnitOfWork())
            {
                orderList = work.OrderRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID)).ToList();
            }
            foreach (var task in tasks)
            {
                var orderExpand = orderTradeExpandList.FirstOrDefault(x => x.OrderTradeID == task.OrderTradeID) ?? new OrderTradeExpand();
                if (string.IsNullOrWhiteSpace(orderExpand.GdtVid)) {
                    orderPaidTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "无GdtVid参数", DateTime.Now);
                    continue;
                }
                var orders = orderList.Where(x => x.OrderTradeID == task.OrderTradeID).ToList();
                var res= Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfo(new Mc.ClientUser.Service.ContractModel.GetUserSNSInfoRequest
                {
                    MallID = task.MallID,
                    SNSType = Mc.Mall.Enum.SNSType.WeiXin,
                    UserID = orders.FirstOrDefault().UID
                }) ;
                if (res.Code != 1) {
                    orderPaidTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "获取用户信息失败", DateTime.Now);
                }
                foreach (var order in orders)
                {
                    var mqBody = new INJOYOrderPaidMqBody();
                    mqBody.OrderNo = order.OrderNo;
                    mqBody.MallID=order.MallID;
                    mqBody.OrderAmount = order.TotalPrice + order.PostFee;
                    mqBody.GdtVid = orderExpand.GdtVid;
                    mqBody.AppID = res.Data.WxMiniAppID;
                    mqBody.OpenID = res.Data.WxMiniOpenID;
                    try
                    {
                        MQHelper.Publish(mqBody, _ROUTEKEY, _EXCHANGE);
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError("卓悦订单支付成功消息推送失败："+JsonConvert.SerializeObject(mqBody));
                        orderPaidTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "卓悦订单支付成功消息推送失败", DateTime.Now);
                        continue;
                    }
                  
                }
                orderPaidTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "执行成功", DateTime.Now);
            }

            return JobResponse<string>.Ok("执行成功");
        }
    }
}
