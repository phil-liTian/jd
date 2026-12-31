using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 寄存方式
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DepositItem
    {
        /// <summary>
        /// 唯一标识 GUID
        /// </summary>
        public string UniqueID { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 酒窖简介
        /// </summary>
        public string Intro { get; set; }

        /// <summary>
        /// 寄存说明
        /// </summary>
        public string Desc { get; set; }
       

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 每瓶每年寄存费用 一年按照12月来算
        /// </summary>
        public decimal UnitFee { get; set; }


        /// <summary>
        /// 免费时长(单位月)
        /// </summary>
        public decimal FreeDuration { get; set; }

        /// <summary>
        /// 货架数量
        /// </summary>
        public int ShelfQuantity { get; set; }

        /// <summary>
        /// 网格数量
        /// </summary>
        public int ShelfGridQuantity { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 类型 0、1 普通  2 厂长推荐  
        /// </summary>
        public DepositTypeEnum Type { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DepositItem() {
            Type = DepositTypeEnum.General;
        }
    }
}