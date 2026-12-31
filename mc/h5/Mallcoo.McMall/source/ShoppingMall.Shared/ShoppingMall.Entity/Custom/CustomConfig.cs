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
    /// 商品定制活动规则配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomConfig:BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动Id 关联表 CustomActivity
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 定制类型
        /// </summary>
        public CustomConfigType Type { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Id  product_property_value表ID
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// skuid
        /// </summary>
        public string SkuID { get; set; }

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
        public List<ColorAttribute> ColorAttr { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        public CustomConfig() { 
        
        }

        /// <summary>
        /// 构造
        /// </summary>
        public CustomConfig(CustomConfigType type) {
            SizeAttr = new List<SizeAttribute>();
            ColorAttr = new List<ColorAttribute>();
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Type = type;
        }
    }
}
