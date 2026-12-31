using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HGY
{
    /// <summary>
    /// 人到场通知VIP客服大使
    /// </summary>
    public class SendMessageRequest
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 面孔
        /// </summary>
        public string FaceId { get; set; }
        /// <summary>
        ///  时间
        /// </summary>
        public DateTime Time { get; set; }
        /// <summary>
        ///  设备ID
        /// </summary>
        public string DeviceId { get; set; }
    }
}
