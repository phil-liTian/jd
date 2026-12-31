using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 17:56:55
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Model
{
    public class RefundInfoModel
    {

        /// <summary>
        /// 收银员
        /// </summary>
        public string CashierID { get; set; }
        /// <summary>
        /// /创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>

        public string DevShopID { get; set; }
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
        public int RefundAmount { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderID { get; set; }
        /// <summary>
        /// 退款流水号
        /// </summary>
        public string ReturnID { get; set; }
        /// <summary>
        /// 退款方式 （1.原路 2.现金）
        /// </summary>
        public int ReturnMethod { get; set; }
        /// <summary>
        /// 退款状态（1.待退款 2.已退款 3.已取消）
        /// </summary>
        public int Status { get; set; }
    }
}
