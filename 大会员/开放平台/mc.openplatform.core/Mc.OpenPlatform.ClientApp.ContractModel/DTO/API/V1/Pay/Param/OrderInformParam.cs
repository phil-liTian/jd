using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 15:47:17
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param
{
    public class OrderInformParam
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 实际支付金额
        /// </summary>
        public int PaymentAmount { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }

        /// <summary>
        /// 支付流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        ///交易类型1.银行卡 2.现金 3.扫码支付（收款码）4.扫码支付（扫一扫）
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        ///支付渠道1.支付宝 2.微信支付 3.会员付 4.预付卡 
        /// </summary>
        public int PayMethod { get; set; }
    }
}
