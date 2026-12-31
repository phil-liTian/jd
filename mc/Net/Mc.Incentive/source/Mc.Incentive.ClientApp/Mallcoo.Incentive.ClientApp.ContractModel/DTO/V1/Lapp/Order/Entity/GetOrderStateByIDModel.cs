using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 获取当前订单状态 出参
    /// </summary>
    public class GetOrderStateByIDModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单当前状态
        /// </summary>
        public OrderStateType OrderState { get; set; }
    }
    public class GetOrderStateByIDResponse : LappResponse<GetOrderStateByIDModel> { }
}
