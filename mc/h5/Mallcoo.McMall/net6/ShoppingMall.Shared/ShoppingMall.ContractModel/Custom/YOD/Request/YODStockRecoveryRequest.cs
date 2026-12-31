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
    public class YODStockRecoveryRequest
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
        /// sku集合
        /// </summary>
        public List<SkuDto> SkuList { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperatorName { get; set; }


    }

    /// <summary>
    /// 退还库存sku集合
    /// </summary>
    public class SkuDto
    {
        /// <summary>
        /// 商品SKUID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 返回库存
        /// </summary>
        public int Stock { get; set; }
    }

}
