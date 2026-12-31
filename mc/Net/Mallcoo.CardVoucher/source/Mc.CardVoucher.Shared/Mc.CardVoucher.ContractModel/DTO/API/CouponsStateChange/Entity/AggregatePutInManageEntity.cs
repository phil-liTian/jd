using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange
{
    /// <summary>
    /// 卡券投放聚合数据
    /// </summary>
    public class AggregatePutInManageEntity
    {
        /// <summary>
        /// 卡券ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 投放渠道数量
        /// </summary>
        public int Count { get; set; }
    }
}
