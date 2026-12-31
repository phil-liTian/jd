using Mc.Custom.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 东航积分
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CeAirBonusRecord : IAutoIncr<long>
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
        public long UID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 兑换编号
        /// </summary>
        public string ExchangeNo { get; set; }

        /// <summary>
        /// Sync批次编号
        /// </summary>
        public string TransNo { get; set; }

        /// <summary>
        /// 万里行卡号
        /// </summary>
        public string CeCardNo { get; set; }

        /// <summary>
        /// 积分数
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 东航积分数
        /// </summary>
        public int CeAirBonus { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public CeAirBonusStatus Status { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExchangeTime { get; set; }

        /// <summary>
        /// 东航积分同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }
    }
}
