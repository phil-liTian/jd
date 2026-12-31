using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 领取抽奖机会返回的实体
    /// </summary>
    public class GetLotteryOneModel
    {
        /// <summary>
        /// 赠品ID
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 发放状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放描述
        /// </summary>
        public string SendMsg { get; set; }
    }
    public class GetLotteryOneResponse : ResponseModel<GetLotteryOneModel> { }
}
