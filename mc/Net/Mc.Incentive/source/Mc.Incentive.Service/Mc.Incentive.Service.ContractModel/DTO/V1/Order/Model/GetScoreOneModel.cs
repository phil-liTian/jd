using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 积分单份领取返回实体
    /// </summary>
    public class GetScoreOneModel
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
        /// 发放积分描述
        /// </summary>
        public string SendMsg { get; set; }
    }

    public class GetScoreOneResponse : ResponseModel<GetScoreOneModel> { }
}
