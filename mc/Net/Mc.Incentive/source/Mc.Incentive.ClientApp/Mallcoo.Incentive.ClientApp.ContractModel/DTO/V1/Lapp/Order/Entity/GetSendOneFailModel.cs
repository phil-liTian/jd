using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 领取单份赠品的返回参数
    /// </summary>
    public class GetSendOneFailModel
    {
        /// <summary>
        /// 赠品ID
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 发放积分状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放赠品的结果描述
        /// </summary>
        public string SendMsg { get; set; }
    }
    public class GetSendOneFailResponse : LappResponse<GetSendOneFailModel> { }
}
