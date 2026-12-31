using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Request
{
    /// <summary>
    /// 订单提交（立即下单）
    /// </summary>
    public class VirtualSubmitForCQRequest : BaseForVirtualRequest
    {

        /// <summary>
        /// 第三方单号（唯一）
        /// </summary>
        public string ThirdOrderID { get; set; }

        /// <summary>
        /// 充值账号（话费商品则为手机号）
        /// </summary>
        public string RechargeNumber { get; set; }

        /// <summary>
        /// 商品sku 编码
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 数量 ，话费商品只能为1 ，直充商品 0~99
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 售卖价格（可以不传，传值时会校验传入价格和当前价格是否相等：如果价格不相等，下单失败。建议必传）
        /// </summary>
        public decimal? SalePrice { get; set; }

        /// <summary>
        /// 操作账号id
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

    }
}
