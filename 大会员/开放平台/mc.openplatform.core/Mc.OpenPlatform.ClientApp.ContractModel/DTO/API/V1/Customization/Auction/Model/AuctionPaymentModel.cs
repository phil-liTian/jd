using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Auction.Model
{
    /// <summary>
    /// [拍卖下单支付]返回结果
    /// </summary>
    public class AuctionPaymentModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 猫酷支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 猫酷支付页地址
        /// </summary>
        public string PayOrderURL { get; set; }



    }
}
