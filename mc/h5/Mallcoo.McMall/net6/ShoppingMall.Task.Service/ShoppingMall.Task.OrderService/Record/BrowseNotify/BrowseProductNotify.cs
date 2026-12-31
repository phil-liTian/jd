using Newtonsoft.Json;
using System;

namespace ShoppingMall.Task.OrderService.Record.BrowseNotify
{
    public class BrowseProductNotify : IBrowseNotify
    {
        private string _ROUTEKEY = "Shopping_BrowseProduct";
        public bool Notify(BaseBrowseMQBody mqbody)
        {
            var traceId = Guid.NewGuid().ToString("n");
            var result = true;
            //Loger.GetInstance.LogInfo($"ProductBrowse_数据推送开始:{JsonConvert.SerializeObject(mqbody)}", traceId);
            try
            {
                result = MQHelper.Publish<BaseBrowseMQBody>(mqbody, _ROUTEKEY);
                //Loger.GetInstance.LogInfo($"ProductBrowse_数据推送结束", traceId);

            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"ProductBrowse_数据推送出错:{JsonConvert.SerializeObject(mqbody)}，错误信息：{ex.Message}", traceId);
                result = false;
            }

            return result;
        }
    }
}
