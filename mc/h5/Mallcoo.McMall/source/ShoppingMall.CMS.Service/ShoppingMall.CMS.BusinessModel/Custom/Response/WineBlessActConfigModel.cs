using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class WineBlessActConfigModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动期数标识
        /// </summary>
        public string RoundNo { get; set; }

        /// <summary>
        /// 单人领券上限
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime ActEndTime { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string ActStartTimeDesc { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public string ActEndTimeDesc { get; set; }
    }
}
