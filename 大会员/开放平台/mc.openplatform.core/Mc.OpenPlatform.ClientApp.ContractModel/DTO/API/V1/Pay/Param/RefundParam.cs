using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 17:41:15
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param
{
    public class RefundParam
    {
        /// <summary>
        /// 收银员
        /// </summary>

        public string CashierID { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevShopID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 外部退款单号
        /// </summary>
        public string OutRefundID { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public int ReturnAmount { get; set; }
        /// <summary>
        /// 退款方式
        /// </summary>
        public int ReturnMethod { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
    }
}
