using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    public class ProductStateBatchForCQModel
    {
        /// <summary>
        /// 商品sku编码
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 上下架状态 10 上架 20 下架
        /// </summary>
        public int SkuState { get; set; }
    }
}
