using Mc.Custom.Enum.DataSync;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.QDJinMao
{
    /// <summary>
    /// 金茂消费积分上限
    /// </summary>
    public class JMConsumeBonuSupperLimit : LBaseMPEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public JMConsumeBonuSupperLimit()
        {
            IsDel = false;
        }
        /// <summary>
        /// 每天个人次数上限
        /// </summary>
        public int PerDailyTimes { get; set; }
        /// <summary>
        /// 每天个人积分上限
        /// </summary>
        public decimal PerDailyBonus { get; set; }
        /// <summary>
        /// 每月个人次数上限
        /// </summary>
        public int PerMonthlyTimes { get; set; }
        /// <summary>
        /// 每月个人积分上限
        /// </summary>
        public decimal PerMonthlyBonus { get; set; }
        /// <summary>
        /// 优先级
        /// </summary>
        public int Priority { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EffectTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 同步状态
        /// </summary>
        public DataSyncStatus SyncStatus { get; set; }
        /// <summary>
        /// 同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }
        /// <summary>
        /// 同步异常
        /// </summary>
        public string SyncException { get; set; }
        /// <summary>
        /// 关联ID
        /// </summary>
        public string RelationID { get; set; }
    }
}
