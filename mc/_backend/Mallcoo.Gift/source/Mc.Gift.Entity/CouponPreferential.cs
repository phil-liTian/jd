using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 商场优惠规则
    /// </summary>
    public class CouponPreferential : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string DiscountName { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 券类型 1|代金券
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|2:每次(单)x张|0:不限
        /// </summary>
        public int CouponLimitType { get; set; }

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEverytime { get; set; }

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #region 创建人时间，修改人时间
        /// <summary>
        /// 创建人ID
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

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        #endregion
    }
}
