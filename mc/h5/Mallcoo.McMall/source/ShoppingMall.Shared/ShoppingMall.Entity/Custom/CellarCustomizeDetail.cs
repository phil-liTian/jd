using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酒窖定制配置 目前为寄送时重新选择配置时记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CellarCustomizeDetail : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 关联商品配置ID
        /// </summary>
        public long CustomConfigID { get; set; }

        /// <summary>
        /// 定制 类型 
        /// </summary>
        public CustomizeDetailTypeEnum DetailType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 关联酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 关联酒窖寄送明细ID
        /// </summary>
        public long RID { get; set; }


        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 定制类型
        /// </summary>
        public CustomConfigType Type { get; set; }


        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Id 
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 属性1
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 属性2
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 属性3
        /// </summary>
        public string Property3 { get; set; }

        /// <summary>
        /// 属性4
        /// </summary>
        public string Property4 { get; set; }

        /// <summary>
        /// 图片1
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 图片2
        /// </summary>
        public string Photo2 { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 尺寸
        /// </summary>
        public List<SizeAttribute> SizeAttr { get; set; }

        /// <summary>
        /// 字体与颜色
        /// </summary>
        public List<FontAttribute> FontAttr { get; set; }

        /// <summary>
        /// 定制状态
        /// </summary>
        public CustomStatus CustomStatus { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 主题配置ID（CustomTitleConfig表ID）
        /// </summary>
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 主题模板配置ID（CustomTitleTemplate表ID）
        /// </summary>
        public long TitleTemplateID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CellarCustomizeDetail() {
            DetailType = CustomizeDetailTypeEnum.CellarDelivery;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            CustomStatus = CustomStatus.UnCustom;
        }

    }
}
