using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    public class MQDouyinMallCard
    {

        /// <summary>
        /// 抖音用户的唯一标记id；
        /// </summary>
        public string OpenId { get; set; }

        /// <summary> 
        /// 手机号 
        /// </summary> 
        public string Mobile { get; set; }

        /// <summary> 
        /// 用户ID 
        /// </summary> 
        public long UserID { get; set; }

        /// <summary> 
        /// 集团ID 
        /// </summary> 
        public long ProjectType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime CreateTime { get; set; }

    }
}
