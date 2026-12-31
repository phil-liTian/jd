using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Models
{
    /// <summary>
    /// 订阅消息基础字段类，用于日志等
    /// </summary>
    public class BasicMQMessageModel
    {
        public static string[] MallIdElementNames = new[] { "mallid", "mall_id", "mid" };
        public static string[] UserIdElementNames = new[] { "userid", "user_id", "uid" };
        public long? MallId { get; set; }
        public long? UserId { get; set; }
        public Newtonsoft.Json.Linq.JToken JToken { get; set; }
        public long GetMallId()
        {
            if (MallId.HasValue)
            {
                return MallId.Value;
            }
            return 0;
        }
        public long GetUserId()
        {
            if (UserId.HasValue)
            {
                return UserId.Value;
            }
            return 0;
        }
    }
}
