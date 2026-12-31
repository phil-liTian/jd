using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository.OfflineConsume;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.Offline
{

    [DependencyIoc(typeof(OffLineConsumeService))]
    public class OffLineConsumeService
    {
        static OffLineConsumeOrderRepository _offLineConsumeOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<OffLineConsumeOrderRepository>();

        static OffLineConsumeBonusTaskRepository _offLineConsumeBonusTaskRep= GlobalAppContext.ServiceProvider.GetRequiredService<OffLineConsumeBonusTaskRepository>();


        /// <summary>
        /// 刷消费订单数据
        /// </summary>
        /// <returns></returns>
        public async Task<string> DoOfflineConsumeOrderBrush()
        {
            int execCount = 0;

            DateTime startTime = new DateTime(2022, 02, 14);

            string startCreateTime = "2022-02-15 08:23:56";
            string startEndTime = "2022-02-15 23:20:56";

            var offlineOrders = await _offLineConsumeOrderRep.GetOffLineOrderListByCreateTime(startCreateTime, startEndTime);
            if (offlineOrders != null && offlineOrders.Count > 0)
            {
                foreach (var order in offlineOrders)
                {

                    if (order.UserId > 0 && order.ShopId > 0)
                    {
                        //插入消费积分任务
                        var task = new OffLineConsumeBonusTask
                        {
                            DeviceID = "",
                            ShopId = order.ShopId,
                            MallID = order.MallId,
                            RetryCount = 8,
                            Channel = 9,
                            State = NotifyState.Watting,
                            TradeSerialNo = order.TradeNo,
                            UserID = order.UserId,
                            IsCompleted = true,
                            TradeNo = order.TradeNo,
                            NextExtTime = DateTime.Now.AddSeconds(10),
                            Interval = 15,
                            TradeType=1,
                            PayChannel=order.PayChannel,
                            TradeTime=order.TradeTime
                        };
                        task.Amount = Convert.ToDouble(Math.Round(order.Amount * 0.01, 2));

                        if (order.PayChannel == OffLinePayChannel.AliKouBei)
                        {
                            task.Channel = 5;
                        }
                        else if (order.PayChannel == OffLinePayChannel.TMallCloudMall)
                        {
                            if (order.ProductType == OffLineProductType.AliDirect)
                            {
                                task.Channel = 8;
                            }
                            else
                            {
                                task.Channel = 80;
                            }
                        }
                        else if (order.PayChannel == OffLinePayChannel.WeiXinMall)
                        {
                            task.Channel = 9;
                        }
                        else if (order.PayChannel == OffLinePayChannel.YunShanFuMall)
                        {
                            task.Channel = 12;
                        }
                        await _offLineConsumeBonusTaskRep.InsertAsync(task);
                        execCount++;
                    }
                }
            }
            return $"消费刷{execCount}条记录";
        }

    }
}
