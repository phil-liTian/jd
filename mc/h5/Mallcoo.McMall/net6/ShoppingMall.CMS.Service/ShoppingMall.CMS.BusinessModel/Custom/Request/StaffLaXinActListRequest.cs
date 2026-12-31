using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{

    /// <summary>
    /// 获取员工分享官开单作业 列表
    /// </summary>
    public class StaffLaXinActListRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 员工分享官id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 1 进行中 2 已完成
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 完成时间，起始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 完成时间 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
