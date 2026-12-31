using Mc.ClientUser.Enum;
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
    /// 会员升降级记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GradeRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 触发升级商场ID
        /// </summary>
        public long TriggerMallID { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// 消费积分ID
        /// </summary>
        public long ConsumeBonusID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 升降级类型
        /// </summary>
        public GradeType GradeType { get; set; }
        /// <summary>
        /// 是否创建卡
        /// </summary>
        public bool IsCreatCard { get; set; }

        /// <summary>
        /// 会员卡等级名称(调整后)
        /// </summary>
        public string TitleAfter { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整后）
        /// </summary>
        public long CardTypeAfterID { get; set; }

        /// <summary>
        /// 会员卡等级名称（调整前）
        /// </summary>
        public string TitleBefore { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整前）
        /// </summary>
        public long CardTypeBeforeID { get; set; }
        /// <summary>
        /// 是否手动调整
        /// </summary>
        public bool IsHandadjustment { get; set; }
        /// <summary>
        /// 升级后积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 是否属于重算创建的记录
        /// </summary>
        public bool IsRecalculateCreate { get; set; }
        /// <summary>
        /// 是否属于无效的记录
        /// </summary>
        public bool IsInvalid { get; set; }
        /// <summary>
        /// 升降级时间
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
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 升降级规则ID
        /// </summary>
        public long? GradeChangeRuleID { get; set; }

        /// <summary>
        /// 升降级变更类型
        /// </summary>
        public GradeChangeType? GradeChangeType { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public GradeRecord()
        {
            CreateTime = DateTime.Now;
            IsCreatCard = false;
        }
    }
}
