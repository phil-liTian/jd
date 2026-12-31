using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    /// <summary>
    /// 获取场次返回值
    /// </summary>
    public class GetSessionListModel
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime SessionEndTime { get; set; }
    }
}