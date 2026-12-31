using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 库存变更接口入参
    /// </summary>
    public class YODStockDeductRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 接口标识符(订货单单号)
        /// </summary>
        public string PurchaseOrderNo { get; set; }

        /// <summary>
        /// 扣减商品库存集合
        /// </summary>
        public List<ProductSkuItem> ProductSkus { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YODStockDeductRequest() {
            ProductSkus = new List<ProductSkuItem>();
        }

    }

    /// <summary>
    /// 扣减商品库存信息
    /// </summary>
    public class ProductSkuItem
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Ids(skuid)
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
    }


}
