using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Upgrade
{
    /// <summary>
    /// 会员卡自动升级配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SpecialBonusRecord : IAutoIncr<long>
    {
        /// <summary>
        ///  ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 所属年
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 原始积分
        /// </summary>
        public double SrcBonus { get; set; }

        /// <summary>
        /// 计算积分
        /// </summary>
        public double CalcBonus { get; set; }

        /// <summary>
        /// 实际积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 交易编码
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        ///积分时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BonusTime { get; set; } = DateTime.Now;
    }
}
