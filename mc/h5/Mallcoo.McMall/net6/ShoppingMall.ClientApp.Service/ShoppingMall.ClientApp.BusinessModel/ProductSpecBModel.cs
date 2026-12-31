using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class ProductSpecBModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 第三方来源，用于标记是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 京东商品组编号，用于京东江湖商品、京东开普勒商品
        /// </summary>
        public long SkuGroupCode { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 基础属性Ids | 2,3
        /// </summary>
        public string BasePropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 基础属性值Ids | 2,3
        /// </summary>
        public string BasePropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 库存数
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 销售数(预留字段)
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 商品规格编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 是否默认
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// 是否销售
        /// </summary>
        public bool IsSale { get; set; }

        /// <summary>
        /// 是否是活动 仅秒杀与拼团
        /// </summary>
        public bool IsAct { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public PutTypeEnum ActType { get; set; }

        /// <summary>
        /// 活动Id 
        /// </summary>
        public long ActId { get; set; }
        
        /// <summary>
        /// 活动子集Id
        /// </summary>
        public long ActItemId { get; set; }
    }
}
