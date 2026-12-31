using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/8 15:43:36
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param
{
    public  class PosOrderParam
    {

        /// <summary>
        ///第三方商户号
        /// </summary>
        public string DevShopID { get; set; }
        /// <summary>
        ///  终端号（POS机号）
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 外部订单号
        /// </summary>
        public string PosOrderID { get; set; }
        /// <summary>
        /// 收银员编号
        /// </summary>
        public string CashierID { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public int Amount { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
    }
}
