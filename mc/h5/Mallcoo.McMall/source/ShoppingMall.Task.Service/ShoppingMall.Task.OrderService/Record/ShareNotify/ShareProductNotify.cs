using Newtonsoft.Json;
using System;

namespace ShoppingMall.Task.OrderService.Record.ShareNotify
{
    public class ShareProductNotify : IShareNotify
    {
        private string _ROUTEKEY = "Shopping_ShareProduct";
        public bool Notify(BaseShareMQBody record)
        {
            var traceId = Guid.NewGuid().ToString("n");
            var result = true;
            Loger.GetInstance.LogInfo($"ProductShare_数据推送开始:{JsonConvert.SerializeObject(record)}", traceId);
            try
            {
                result = MQHelper.Publish<BaseShareMQBody>(record, _ROUTEKEY);
                Loger.GetInstance.LogInfo($"ProductShare_数据推送结束", traceId);

            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"ProductShare_数据推送出错:{JsonConvert.SerializeObject(record)}，错误信息：{ex.Message}", traceId);
                result = false;
            }

            return result;
        }
    }
}
