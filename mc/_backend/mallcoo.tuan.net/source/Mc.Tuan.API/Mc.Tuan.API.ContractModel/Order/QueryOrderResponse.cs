using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class QueryOrderResponse
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanId { get; set; }

        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }

        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }

        /// <summary>
        /// 支付现金
        /// </summary>
        public decimal PayCash { get; set; }

        /// <summary>
        /// 使用的积分
        /// </summary>
        public long UsedScore { get; set; }

        /// <summary>
        /// 订单详情数据
        /// </summary>
        public List<QueryOrderDetail> OrderDetailList { get; set; }
    }

    public class QueryOrderDetail
    {
        /// <summary>
        /// 订单子项Id
        /// </summary>
        public string OrderDetailId { get; set; }
    }
}
