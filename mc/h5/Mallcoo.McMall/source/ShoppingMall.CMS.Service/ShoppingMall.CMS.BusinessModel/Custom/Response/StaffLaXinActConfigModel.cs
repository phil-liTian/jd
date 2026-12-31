using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 员工分享官拉新活动配置
    /// </summary>
    public class StaffLaXinActConfigModel
    {
        /// <summary>
        /// 活动参与名额
        /// </summary>
        public int Qty { get; set; }

        /// <summary>
        /// 活动参与剩余名额
        /// </summary>
        public int RemainQty { get; set; }

        /// <summary>
        /// 分享次数
        /// </summary>
        public int ShareQty { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 起始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
}
