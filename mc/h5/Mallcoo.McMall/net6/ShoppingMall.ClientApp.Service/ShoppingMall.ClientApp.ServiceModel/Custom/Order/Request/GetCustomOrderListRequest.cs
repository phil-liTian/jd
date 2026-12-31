using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Order
{
    /// <summary>
    /// 获取定制订单列表接口入参DTO
    /// </summary>
    public class GetCustomOrderListRequest : RequestModel
    {
        /// <summary>
        /// 订单状态【必填】
        /// </summary>
        public ListOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 批量定制单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 收件人姓名、收件人手机号
        /// </summary>
        public string SearchKey { get; set; }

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
