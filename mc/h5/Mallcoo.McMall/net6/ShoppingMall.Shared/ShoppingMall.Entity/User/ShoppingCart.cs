using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 购物车
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShoppingCart : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 备用字段1
        /// </summary>
        public string BackupField1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public string BackupField2 { get; set; }

        /// <summary>
        /// 分销人码
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 渠道来源类型
        /// </summary>
        public ChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 渠道码（目前为卓越导购屏 渠道码）
        /// </summary>
        public string ChannelCode { get; set; }

        /// <summary>
        /// 来源 0 商场层购物车  1 餐饮购物车
        /// </summary>
        public CartSourceType SourceType { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShoppingCart()
        {
            Status = Mc.Mall.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            SourceType = CartSourceType.Normal;
        }
    }
}
