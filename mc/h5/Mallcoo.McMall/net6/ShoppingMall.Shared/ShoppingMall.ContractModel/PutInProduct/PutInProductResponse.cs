using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.PutInProduct
{
    /// <summary>
    /// 错误列表
    /// </summary>
    public class PutInProductResponse
    {
        public IEnumerable<ErrorInfo> ErrorList { get; set; }

        public IEnumerable<PutInItem> putInItems { get; set; }
    }
    /// <summary>
    /// 错误对象
    /// </summary>
    public class ErrorInfo
    {

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }
        /// <summary>
        /// spec表Id
        /// </summary>
        public long SpecId { get; set; }

    }
    /// <summary>
    /// 投放记录
    /// </summary>
    public class PutInItem {
        public long ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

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
