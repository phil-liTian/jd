using Mc.Tuan.API.ContractModel.Dto;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 支付单列表响应
    /// </summary>
    public class ListResponse : ResponseModel<List<OrderDto>>
    {

    }

    public class ListResponse2 : ResponseModel<ListResponse2Model>
    {

    }

    public class ListResponse2Model
    {
        public List<OrderDto> Orders { get; set; }

        public bool NewPay { get; set; }
    }
}
