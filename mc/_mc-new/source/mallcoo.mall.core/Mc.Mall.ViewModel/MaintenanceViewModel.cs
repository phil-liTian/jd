using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
    /// <summary>
    /// 维保列表实体
    /// </summary>
    public class MaintenanceViewModel
    {
        /// <summary>
        /// 维保ID
        /// </summary>
        public long ID { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set;}

        /// <summary>
        /// 历史记录ID
        /// </summary>
        public long HistoryID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 区域ID值[列表时直接对应关系展示]
        /// </summary>
        public string AreaID { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 维保生效时段
        /// </summary>
        public string MaintenanceTime { get; set; }

        /// <summary>
        /// 维保实开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 维保结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 维保实际结束时间
        /// </summary>
        public string ActualEndTime { get; set; }

        /// <summary>
        /// 维保上线时间
        /// </summary>
        public string OnlineTime { get; set; }

        /// <summary>
        /// 维保周期【手动填写】
        /// </summary>
        public long Period { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 项目等级
        /// </summary>
        public string Grade { get; set; }

        /// <summary>
        /// 续费情况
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
        /// 商场总用户数(从BI取)
        /// </summary>
        public long TotalUsers { get; set; }

        /// <summary>
        /// 是否开启紧急延期
        /// </summary>
        public bool IsEmergencyDelay { get; set; }

        /// <summary>
        /// 是否强制停用
        /// </summary>
        public bool IsForcedDisuse { get; set; }

        /// <summary>
        /// 维保状态
        /// </summary>
        public MaintenanceStatus Status { get; set; }
        
        /// <summary>
        /// 审核类型【1、续保审核;2、延期审核】
        /// </summary>
        public int AuditType { get; set; }

        /// <summary>
        /// 商场状态
        /// </summary>
        public Status MallStatus { get; set; }

        /// <summary>
        /// 商场类型（1.正式，2.测试）
        /// </summary>
        public int MallType { get; set; }
    }
}
