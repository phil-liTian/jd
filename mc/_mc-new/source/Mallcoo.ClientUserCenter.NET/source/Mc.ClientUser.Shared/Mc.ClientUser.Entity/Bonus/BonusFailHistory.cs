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
    /// 积分失败日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusFailHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
       /// <summary>
       /// 商场ID
       /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public double? Bonus { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double? Cost { get; set; }
       
        /// <summary>
        ///积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        ///积分失败原因
        /// </summary>
        public string ErrMsg { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }

        public BonusFailHistory()
        {
            CreateTime = DateTime.Now;
        }
    }
}
