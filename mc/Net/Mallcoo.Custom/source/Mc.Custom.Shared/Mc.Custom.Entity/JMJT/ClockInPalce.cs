using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.JMJT
{
    /// <summary>
    /// 金茂集团打卡地点
    /// </summary>
    public class ClockInPalce: LBaseMPEntity
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ClockInActivityId { get; set; }
        /// <summary>
        /// 打卡点名称
        /// </summary>
        [SubDisplayName("投放点/人员名单", 0)]
        public string ClockIn { get; set; }
        /// <summary>
        /// 打卡点地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// icon图片
        /// </summary>
        public string iconImg { get; set; }
        /// <summary>
        /// 二维码
        /// </summary>
        public string QRCode { get; set; }
    }
}
