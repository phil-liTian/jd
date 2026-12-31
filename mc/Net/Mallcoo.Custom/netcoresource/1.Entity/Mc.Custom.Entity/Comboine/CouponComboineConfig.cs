using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons.Comboine
{
    /// <summary>
    /// 券组合核销配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponComboineConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场id
        /// </summary>
        public virtual long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public virtual string MallName { get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 商户Ids
        /// </summary>
        public List<long> ShopIds { get; set; }
        /// <summary>
        /// 是否优惠金额限制
        /// </summary>
        public bool IsPromotionLimit { get; set; }
        /// <summary>
        /// 优惠金额上限
        /// </summary>
        public decimal PromotionLimit { get; set; }
        /// <summary>
        /// 是否券使用数量限制
        /// </summary>
        public bool IsUseCouponNumLimit { get; set; }
        /// <summary>
        /// 券使用数量上限
        /// </summary>
        public int UseCouponNumLimit { get; set; }
        /// <summary>
        /// 券组合类型
        /// </summary>
        public Enum.Coupons.CouponComboine.ComboineType ComboineType { get; set; }
        /// <summary>
        /// 券规则列表
        /// </summary>
        public List<CouponComboineConfigCVRItemModel> CouponRuleList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Enum.Coupons.CouponComboine.Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public virtual long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public virtual string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public virtual long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public virtual string Updator { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public virtual bool IsDel { get; set; }
    }
}
