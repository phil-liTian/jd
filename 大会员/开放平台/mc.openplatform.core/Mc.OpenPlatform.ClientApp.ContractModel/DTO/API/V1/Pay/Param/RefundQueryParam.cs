using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 17:54:25
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param
{
    public class RefundQueryParam
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevShopID { get; set; }
        /// <summary>
        /// 最小ID
        /// </summary>
        public string MinID { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundID { get; set; }

        /// <summary>
        /// 退款流水号
        /// </summary>
        public string ReturnID { get; set; }
        /// <summary>
        /// 结束创建时间
        /// </summary>
        public DateTime? SearchEndTime { get; set; }
        /// <summary>
        /// 开始创建时间
        /// </summary>
        public DateTime? SearchStartTime { get; set; }
        /// <summary>
        /// 退款状态（1.待退款 2.已退款 3.已取消）
        /// </summary>
        public int Status { get; set; }

    }
}
