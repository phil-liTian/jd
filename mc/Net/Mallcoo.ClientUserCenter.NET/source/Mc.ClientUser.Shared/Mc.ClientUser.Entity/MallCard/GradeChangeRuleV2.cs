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
    /// 会员升降级规则V2
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GradeChangeRuleV2 : IAutoIncr<long>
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

        /// <summary>
        /// 升降级规则条件集合
        /// </summary>
        public List<GradeCondition> GradeConditionList { get; set; }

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

        public GradeChangeRuleV2()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

        /// <summary>
        /// 升降级规则条件
        /// </summary>
        [BsonIgnoreExtraElements]
        public class GradeCondition
        {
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
            /// 升级条件
            /// </summary>
            public UpGradeCondition UpGradeCondition { get; set; }

            /// <summary>
            /// 升降级数值
            /// </summary>
            public double ConditionValue { get; set; }
            #endregion

            /// <summary>
            /// 升降级时间年条件（变为当前等级之日起n年内）
            /// </summary>
            public GradeYearCondition GradeTimeYearCondition { get; set; }
        }
    }
}
