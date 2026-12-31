using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XYTGHGiftCouponAuditSetting : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public bool IsDel { get; set; }
        /// <summary>
        /// 对应的券关联关系ID
        /// </summary>
        public long XYTGHGiftCouponSettingID { get; set; }
        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }
        /// <summary>
        /// 卡券规则编号
        /// </summary>
        public string CardVoucherRuleNo { get; set; }
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string CouponName { get; set; }

        public List<XYTGHGiftCouponAuditShopInfo> ShopInfos { get; set; }

        #region 海鼎
        public string GiftID { get; set; }
        public string GiftName { get; set; }
        public string ActivityID { get; set; }
        public string ActivityName { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        #endregion

        #region 修改记录字段
        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        ///创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }

    public class XYTGHGiftCouponAuditShopInfo
    {
        public long ShopID { get; set; }
        public string ShopName { get; set; }

        /// <summary>
        /// 成本
        /// </summary>
        public double Cost { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
        public double Discount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountedPrice { get; set; }
    }
}
