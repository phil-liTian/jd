using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 券
    /// </summary>
    public class CircleCoupon
    {
        /// <summary>
        /// 券图片（跟券无关选择券之后上传的图片）
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券规则
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 券种类
        /// </summary>
        public CouponCenter.Enum.CardVoucherType Type { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        [BsonIgnore]
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        [BsonIgnore]
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }

        [BsonIgnore]
        public int? UpdatePutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }
        /// <summary>
        /// 投放时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PushTime { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string ValidityPeriod { get; set; }
    }
}
