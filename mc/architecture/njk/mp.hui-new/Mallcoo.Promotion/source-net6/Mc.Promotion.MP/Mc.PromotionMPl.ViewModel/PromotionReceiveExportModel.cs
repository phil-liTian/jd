using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PromotionMPl.ViewModel
{
    public class PromotionReceiveExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动优惠ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime? ReceiveStartTime { get; set; }
        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime? ReceiveEndTime { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 领取状态
        /// </summary>
        public int ReceiveStatus { get; set; }
    }
}
