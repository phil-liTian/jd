using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 微信关注/取消关注事件
    /// </summary>
    public class MQWXSubscribe
    {
        /// <summary> 
        /// 商场ID 
        /// </summary> 
        public long MallID { get; set; }
        /// <summary> 
        /// 用户ID 
        /// </summary> 
        public long UserID { get; set; }
        /// <summary>
        /// 是否关注(true:关注，false:取消关注)
        /// </summary>
        public bool IsSubscribe { get; set; }
        /// <summary>
        /// 是否首次关注
        /// </summary>
        public bool IsFirstSubscribe { get; set; }
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 关注/取消关注时间
        /// </summary>
        public DateTime CreateTime { get; set; }

    }
}
