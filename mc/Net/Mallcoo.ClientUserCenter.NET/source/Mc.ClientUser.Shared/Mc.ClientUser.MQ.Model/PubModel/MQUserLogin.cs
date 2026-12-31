using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 用户登录事件
    /// </summary>
    public class MQUserLogin
    {
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }
        /// <summary>
        /// 登录方式
        /// </summary>
        public UserLoginWays LoginWay { get; set; }
        /// <summary>
        /// 登录时间
        /// </summary>
        public DateTime LoginTime { get; set; }
    }
}
