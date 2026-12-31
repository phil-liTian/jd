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
    public class RefundInfoResponseModel
    {
        /// <summary>
        /// 总数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 退款单信息
        /// </summary>
        public List<RefundInfoModel> OrderInfoList { get; set; }

    }
}
