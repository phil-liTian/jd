using Mc.Mall.Enum;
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
    /// 维保
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Maintenance : BaseClass, IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 区域ID值
        /// </summary>
        public long AreaID { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 维保开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 维保结束时间【非正常续保时间增加都是这个】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 下一期维保开始时间【正常时:当期结束时间；维保期结束一段时间再续保可以选择续保开始时间】
        /// 【当前时间小于等于维保结束时间[EndTime],不让修改这个字段,否则可以修改】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextActualStartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextActualEndTime { get; set; }

        /// <summary>
        /// 当期实际维保结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActualEndTime { get; set; }

        /// <summary>
        /// 上线时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OnlineTime { get; set; }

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
        /// 是否开启紧急延期
        /// </summary>
        public bool IsEmergencyDelay { get; set; }

        /// <summary>
        /// 是否强制停用
        /// </summary>
        public bool IsForcedDisuse { get; set; }
        
        /// <summary>
        /// 维保是否不关联开始时间【false:关联;True:不关联】
        /// </summary>
        public bool IsNotRelationStartTime { get; set; }

        /// <summary>
        /// 维保状态
        /// </summary>
        public MaintenanceStatus Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public string ContractNumber { get; set; }

        /// <summary>
        /// 执行时间【用于执行任务判断】
        /// </summary>
        public long ExecuteTime { get; set; }

        /// <summary>
        /// 商场状态
        /// </summary>
        public Status MallStatus { get; set; }

        /// <summary>
        /// 商场类型（1.正式，2.测试）
        /// </summary>
        public int MallType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Maintenance()
        {
            IsForcedDisuse = false;
            IsEmergencyDelay = false;            
            IsNotRelationStartTime = false;//false关联的意思
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            MallType = 1;
        }

    }
}
