using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;

namespace ShoppingMall.CMS.BusinessModel
{
    public class GetSeckillroductStockResponse
    {
       public IEnumerable<SeckillProductStock> list { get; set; }
    }

    public class SeckillProductStock {
        public long ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 投放类型  0 无意义 1 秒杀
        /// </summary>
        public PutTypeEnum PutType { get; set; }

        /// <summary>
        /// 商品来源 0 无意义 1 自建 2 公共
        /// </summary>
        public ProductSource ProductSource { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }
        /// <summary>
        /// 商品prduct_spec表id
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 秒杀商品所占库存
        /// </summary>
        public long StoreCount { get; set; }
        /// <summary>
        /// 秒杀商品剩余库存
        /// </summary>
        public long StoreOverCount { get; set; }


        /// <summary>
        /// 子项ID 比如 秒杀活动 商品子集 ID 自定义 单个活动内唯一 
        /// </summary>
        public string ChildItemId { get; set; }
    }
}
