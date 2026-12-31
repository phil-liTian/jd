using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.API.ContractModel.Dto;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class TuanOrderDetailModel
    {
        /// <summary>
        /// 订单
        /// </summary>
        public OrderDto Order { get; set; }

        /// <summary>
        /// 订单详情集合
        /// </summary>
        public List<OrderItemDto> Orders { get; set; }
    }

    /// <summary>
    /// 团购单详情响应
    /// </summary>
    public class TuanOrderDetailResponse : ResponseModel<TuanOrderDetailModel>
    {
    }
}
