using Mc.Mall.Enum;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class PayTypeModel
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付方式名称
        /// </summary>
        public string PayTypeName { get; set; }
    }

    public class PayTypeResponse: ResponseModel<List<PayTypeModel>>
    {
        
    }
}
