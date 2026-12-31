using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 17:51:22
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param
{
     public class RefundResultParam
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundID { get; set; }
        /// <summary>
        /// 退款流水号
        /// </summary>
        public string RefundOrderID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }
}
