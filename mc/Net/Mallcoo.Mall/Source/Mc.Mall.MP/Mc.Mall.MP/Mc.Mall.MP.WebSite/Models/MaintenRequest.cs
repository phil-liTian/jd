using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 查询维保入参
    /// </summary>
    public class MaintenRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }
        
        /// <summary>
        /// 维保状态
        /// </summary>
        public MaintenanceStatus? Status { get; set; }

        /// <summary>
        /// 商场类型
        /// </summary>
        public int? MallType { get; set; }

        /// <summary>
        /// 是否紧急延期
        /// </summary>
        public bool? IsEmergencyDelay { get; set;}

        /// <summary>
        /// 区域
        /// </summary>
        public string AreaCode { get; set; }

        /// <summary>
        /// 调用方法
        /// </summary>
        public string StrFunc { get; set; }

        /// <summary>
        /// 系统停用时间-startTime
        /// </summary>
        public DateTime? StopStartTime { get; set; }

        /// <summary>
        /// 系统停用时间-endTime
        /// </summary>
        public DateTime? StopEndTime { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; }

    }
}