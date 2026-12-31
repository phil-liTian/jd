//using Mc.MessageCenter.Protocol.Std;
using Mc.Tuan.Util;

namespace Mc.Tuan.AllClientService
{
    /// <summary>
    /// 消息中心服务
    /// </summary>
    public class MessageCenterService
    {
        static Log _log = new Log("MessageCenterService");
        /// <summary>
        /// 获取推送时间
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<int> GetPushMins(long mallId)
        {
            var mins = 5;
            try
            {
                //var request = new SendConfigRequest { MallId = mallId, ModelId = "group", NodeId = "groupstart" };
                //var config = await Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.GetSendConfig(request);
                //if (config.Success && config.Data != null)
                //{
                //    var minStr = config.Data.Options["PushMins"]?.ToString();
                //    if (!string.IsNullOrEmpty(minStr))
                //    {
                //        int.TryParse(minStr, out mins);
                //    }
                //    else mins = 5;
                //}
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return mins;
        }
    }
}
