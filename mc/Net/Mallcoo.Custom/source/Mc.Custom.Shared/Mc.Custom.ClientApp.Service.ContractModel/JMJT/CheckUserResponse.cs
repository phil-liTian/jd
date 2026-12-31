using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.JMJT
{
    public class CheckUserResponse
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否关注
        /// </summary>
        public bool ISSubscribe { get; set; }
        /// <summary>
        /// OPenID
        /// </summary>
        public string Openid { get; set; }
        /// <summary>
        /// 微信昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 微信性别
        /// </summary>
        public GenderType Sex { get; set; }
        /// <summary>
        /// 订阅时间
        /// </summary>
        public DateTime? Subscribe_time { get; set; }
        /// <summary>
        /// 取消订阅时间
        /// </summary>
        public DateTime? CancleSubscribe_time { get; set; }
    }
}
