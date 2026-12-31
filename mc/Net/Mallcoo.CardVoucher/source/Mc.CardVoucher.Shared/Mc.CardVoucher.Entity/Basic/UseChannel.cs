using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 核销渠道
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UseChannel : IAutoIncr<long>
    {
        /// <summary>
        /// 投放渠道ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 枚举渠道值
        /// </summary>
        public CouponChangeChannelV2 ChannelEnumValue { get; set; }

        /// <summary>
        /// 渠道类型
        /// </summary>
        public ChannelType ChannelType { get; set; }

        /// <summary>
        /// 商场ID集合【ChannelType == Custom 时此列有效】
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
    }
}
