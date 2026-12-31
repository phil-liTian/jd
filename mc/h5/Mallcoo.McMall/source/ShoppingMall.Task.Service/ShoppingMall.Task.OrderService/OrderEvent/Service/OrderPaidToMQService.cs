using MongoDB.Driver;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService.OrderEvent.MqBody;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderEvent.Service
{
    /// <summary>
    /// 订单支付成功事件MQ推送
    /// </summary>
    public class OrderPaidToMQService
    {
        private readonly string _ROUTEKEY = WebConfig.RabbitMq_ShoppingMall_OrderPaid_RouteKey;
        #region GetInstance
        private static Lazy<OrderPaidToMQService> _lazy = new Lazy<OrderPaidToMQService>(() => { return new OrderPaidToMQService(); });
        public static OrderPaidToMQService GetInstance => _lazy.Value;
        private OrderPaidToMQService() { }
        #endregion

        #region 仓储
        private static OrderEventTaskRepository rep => RepositoryContainer.Resolve<OrderEventTaskRepository>();
        #endregion

        public void Publish(OrderEventTask task)
        {
            var traceId = Guid.NewGuid().ToString("n");
            var result = true;
            string message = string.Empty;
            try
            {
                result = MQHelper.Publish<OrderPaidMqBody>(new OrderPaidMqBody
                {
                    MallId = task.MallId,
                    TargetId = task.TargetId
                }, _ROUTEKEY);
                if (!result)
                {
                    result = false;
                    message = "推送MQ失败";
                    Loger.GetInstance.LogInfo($"OrderPaidToMQService--推送MQ失败-MallId:{task.MallId}--OrderId:{task.TargetId}", traceId: traceId);
                }
                else
                {
                    Loger.GetInstance.LogInfo($"OrderPaidToMQService--推送MQ成功-MallId:{task.MallId}--OrderId:{task.TargetId}", traceId: traceId);
                }
            }
            catch (Exception ex)
            {
                result = false;
                message = $"推送MQ异常:{ex.Message}";
                Loger.GetInstance.LogError("OrderPaidToMQService--推送MQ异常-MallId:{task.MallId}--OrderId:{task.TargetId}", ex, traceId: traceId);
               
            }
            UpdateTask(task.ID,result,message);
        }

        private void UpdateTask(long taskId,bool isSuccesed,string message) {
            if (isSuccesed)
            {
                rep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Inc(t => t.ExecuteTimes, 1).Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                rep.UpdateOne(x => x.ID == taskId, x => x.Inc(t => t.ExecuteTimes, 1).Set(t => t.Message, message).Set(t => t.UpdateTime, DateTime.Now));
            }
        }


    }
}
