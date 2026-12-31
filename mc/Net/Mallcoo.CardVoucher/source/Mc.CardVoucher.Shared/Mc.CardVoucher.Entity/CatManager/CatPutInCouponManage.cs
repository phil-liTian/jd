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
    /// 猫管家投放管理表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CatPutInCouponManage : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 投放管理ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CatPutInCouponManage()
        {
            State = State.Normal;
        }
    }
}
