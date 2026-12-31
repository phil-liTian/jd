using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 活动日历报名信息入参
    /// </summary>
    public class ActivityCalendarRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 是否使用入参时间【0;否；1:是;】
        /// </summary>
        public int IsUseParamDate { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 是否展示剩余场次【是否查询场次】
        /// </summary>
        public bool IsShowSession { get; set; } = false;

        /// <summary>
        /// 是否查询场次数量
        /// </summary>
        public bool IsSearchSessionQuantity { get; set; } = false;
    }
}
