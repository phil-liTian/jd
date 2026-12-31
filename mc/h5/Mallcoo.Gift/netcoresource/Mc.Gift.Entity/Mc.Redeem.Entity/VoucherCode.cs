using Mc.Redeem.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.Entity
{
    /// <summary>
    /// 导入的券码信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class VoucherCode : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 兑换码基础信息ID
        /// </summary>
        public long RCID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 兑换码类型
        /// </summary>
        public RedeemType RedeemType { get; set; }
        /// <summary>
        /// 发放数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 兑换码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 发放状态
        /// </summary>
        public CodeStatus CodeStatus { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public VoucherCode()
        {
            RedeemType = RedeemType.Coupon;
            CodeStatus = CodeStatus.Normal;
        }
    }
}
