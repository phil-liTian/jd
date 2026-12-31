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
    /// 主题酒标配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomTitleLabelConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 主题配置ID（CustomTitleConfig表ID）
        /// </summary>
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 类型 （3 徽标（原酒标）  4 酒标（原酒标背景）)
        /// </summary>
        public CustomConfigType Type { get; set; }

        /// <summary>
        /// 绑定酒标ID
        /// </summary>

        public long LabelID { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public CustomTitleLabelConfig() {
          
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
