using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BFC
{
    /// <summary>
    /// 会员领取
    /// </summary>
    public class BFCReceiveRights : GAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long BFCCustomMemberRightId { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string BFCCustomMemberName { get; set; }

        /// <summary>
        /// 支付宝等级
        /// </summary>
        public string ZhiFuBaoLevel { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 领取详情
        /// </summary>
        public string ReceiveDetail { get; set; }
    }
}
