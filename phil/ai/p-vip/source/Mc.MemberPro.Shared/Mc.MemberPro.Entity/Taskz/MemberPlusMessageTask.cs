using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员消息推送任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPlusMessageTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 付费会员ID（MemberPlus.ID）
        /// </summary>
        public long MemberPlusID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 付费会员名称
        /// </summary>
        public string MemberPlusName { get; set; }

        /// <summary>
        /// 付费会员的到期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime MemberPlusExpireTime { get; set; }

        /// <summary>
        /// 付费会员到期剩余的天数
        /// </summary>
        public int MemberPlusDaysRemaining { get; set; }

        /// <summary>
        /// 购买订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 购买订单的生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderEnableTime { get; set; }
        
        /// <summary>
        /// 消息类型
        /// </summary>
        public MemberPlusOperateType OperateType { get; set; }

        #region 任务执行信息
        /// <summary>
        /// 返回参数
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 是否处理成功（true：处理成功，false：处理失败）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        #endregion

        public MemberPlusMessageTask()
        {
            this.CreateTime = DateTime.Now;
        }
    }
}
