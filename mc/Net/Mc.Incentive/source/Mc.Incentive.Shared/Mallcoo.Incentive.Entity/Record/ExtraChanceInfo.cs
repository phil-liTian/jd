using Mc.Incentive.Enum;
using Mc.Incentive.Enum.Record;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 用户额外参与机会表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExtraChanceInfo : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 渠道追踪ID（渠道内唯一）
        /// </summary>
        public string ChannelTraceID { get; set; }

        /// <summary>
        /// 追踪ID（ChannelTraceID_Channel）（唯一索引）
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 集团ID【与MallID有且仅有一个】
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 商场ID【与GroupID有且仅有一个】
        /// </summary>
        public long MallID { get; set; }

        #region 用户相关信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion

        #region 满赠规则信息
        /// <summary>
        /// 满赠基础规则ID(IncentiveBaseRule._id)
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠高级规则ID(IncentiveAdvancedRule._id)
        /// </summary>
        public long IARID { get; set; }
        #endregion

        /// <summary>
        /// 参与次数
        /// </summary>
        public int JoinLimitCount { get; set; }

        /// <summary>
        /// 剩余参与次数
        /// </summary>
        public int StoreOverJoinLimitCount { get; set; }

        /// <summary>
        /// 发放渠道
        /// </summary>
        public ChannelType Channel { get; set; }

        #region 名额可用时间
        /// <summary>
        /// 名额可用时间【开始】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableBeginTime { get; set; }

        /// <summary>
        /// 名额可用时间【结束】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableEndTime { get; set; }
        #endregion

        #region 基本信息
        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public StateType State { get; set; }
        #endregion
    }
}
