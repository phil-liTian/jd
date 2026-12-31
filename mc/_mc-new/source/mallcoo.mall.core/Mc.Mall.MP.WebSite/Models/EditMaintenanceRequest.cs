using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 编辑保存入参
    /// </summary>
    public class EditMaintenanceRequest
    {
        /// <summary>
        /// 维保ID
        /// </summary>
        public long ID { get; set;}

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 上线时间
        /// </summary>
        public DateTime OnlineTime { get; set; }

        /// <summary>
        /// 维保周期
        /// </summary>
        public long Period { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set;}

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 项目等级
        /// </summary>
        public string Grade { get; set; }

        /// <summary>
        /// 项目等级
        /// </summary>
        public string Renewal { get; set; }

        /// <summary>
        /// 维保金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 运维人员
        /// </summary>
        public string Maintenancer { get; set; }

        /// <summary>
        /// 运营人员
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 所属区域
        /// </summary>
        public long AreaCode { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public MaintenanceStatus Status { get; set; }
    }
}