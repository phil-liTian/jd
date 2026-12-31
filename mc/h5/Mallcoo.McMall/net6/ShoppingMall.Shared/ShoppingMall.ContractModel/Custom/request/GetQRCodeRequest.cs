using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom
{
    /// <summary>
    /// 获取商品 活动二维码标识
    /// </summary>
    public class GetQRCodeRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 1 邮寄单 2出库单
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 定制单ID / 出库单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 商品码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }
    }
}
