using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券作废（领取撤销）出参
    /// </summary>
    public class CancelSendModel
    {
        /// <summary>
        /// 返回结果集合
        /// </summary>
        public List<CancelSend_Out> CancelSendList { get; set; }
    }
}
