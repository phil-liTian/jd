using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 获取批量定制单列表接口入参DTO
    /// </summary>
    public class GetBCOrderListRequest : RequestModel
    {
        /// <summary>
        /// 订单状态【必填】
        /// </summary>
        public BCListOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 每页展示条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页码（从 1 开始）
        /// </summary>
        public int PageIndex { get; set; }
    }
}
