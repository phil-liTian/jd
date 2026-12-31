using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品自提点配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductPickUpConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 数据编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID(暂时无使用)
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品code
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 关联商户自提点配置表ID
        /// </summary>
        public long StorePickUpConfigID { get; set; }

        /// <summary>
        /// 关联商户自提点配置表ID 仅预约情况下有值
        /// </summary>
        public List<long> PickUpConfigIDList { get; set; }

        /// <summary>
        /// 天数或者小时 
        /// </summary>
        public int Time { get; set; }

        /// <summary>
        /// 逾期时间类型 (小时或天)
        /// </summary>
        public PickUpTimeType TimeType { get; set; }

        /// <summary>
        /// 若固定时段才会有值,开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BeginTime { get; set; }

        /// <summary>
        /// 若固定时段才会有值,结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 逾期处理类型 (自动退款或完成交易)
        /// </summary>
        public PickUpOverDueType OverDueType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        #region others
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 更新者Id
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }

        #endregion
    }
}
