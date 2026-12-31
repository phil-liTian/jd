using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 领取明细(用于返回多券领取明细)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReceiveOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 冻结表ID
        /// </summary>
        public long FreezeID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        [BsonElement("CVRID")]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 区分领取数据
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// 是否已经领取
        /// </summary>
        public bool IsReceive { get; set; }

        /// <summary>
        /// 领取成功（true：领取成功，null或false：未领取或者领取失败）
        /// </summary>
        public bool? ReceiveSuccess { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 有效期描述
        /// </summary>
        public string EffectiveDesc { get; set; }

        /// <summary>
        /// 领取结果描述
        /// </summary>
        public string Desc { get; set; }
    }
}
