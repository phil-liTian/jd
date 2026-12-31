using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 会员升降级规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GradeChangeRule : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 升降级类型
        /// </summary>
        public GradeType GradeType { get; set; }
        /// <summary>
        /// 当前卡类型
        /// </summary>
        public long CurrentMemberCardConfigID { get; set; }
        /// <summary>
        /// 目标卡类型
        /// </summary>
        public long PositionMemberCardConfigID { get; set; }


        #region 时间条件
        /// <summary>
        /// 降级时间条件
        /// </summary>
        public DeGradeTimeCondition DeGradeTimeCondition { get; set; }
        /// <summary>
        /// 升级时间条件
        /// </summary>
        public UpGradeTimeCondition UpGradeTimeCondition { get; set; }
        #endregion

        #region 积分条件
        /// <summary>
        /// 降级条件
        /// </summary>
        public DeGradeCondition DeGradeCondition { get; set; }

        /// <summary>
        /// 降级积分条件(准备废弃字段)
        /// </summary>
        public DeGradeBonusCondition DeGradeBonusCondition { get; set; }

        
        /// <summary>
        /// 升级条件
        /// </summary>
        public UpGradeCondition UpGradeCondition { get; set; }

        
        /// <summary>
        /// 升级积分条件(准备废弃字段)
        /// </summary>
        public UpGradeBonusCondition UpGradeBonusCondition { get; set; }
        /// <summary>
        /// 升降级积分值
        /// </summary>
        public double BonusCondition { get; set; }
        #endregion

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        public GradeChangeRule()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
