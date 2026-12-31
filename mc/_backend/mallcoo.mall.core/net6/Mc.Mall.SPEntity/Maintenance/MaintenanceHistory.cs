using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 维保历史
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MaintenanceHistory : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 维保ID
        /// </summary>
        public long MaintenanceID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 维保开始日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 维保到期日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 类型【1:续保；2:延期；3:修改维保时间；4:强制停用；5:强制启用】
        /// </summary>
        public int OperationType { get; set; }

        /// <summary>
        /// 续保年限Or紧急延期天数
        /// </summary>
        public int UnitCount { get; set; }

        /// <summary>
        /// 支付费用
        /// </summary>
        public decimal PayCost { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 审批状态
        /// </summary>
        public Enum.AuditStatus AuditStatus { get; set; }

        /// <summary>
        /// 审批人ID
        /// </summary>
        public long AuditorID { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string Auditor { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string Opinion { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreaterID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creater { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建时间【即申请时间】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MaintenanceHistory()
        {
            CreateTime = DateTime.Now;
        }
        
    }
}
