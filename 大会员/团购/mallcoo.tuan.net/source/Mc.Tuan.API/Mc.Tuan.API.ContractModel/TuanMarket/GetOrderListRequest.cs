using Mc.Tuan.API.ContractModel.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.TuanMarket
{
    /// <summary>
    /// 获取订单列表请求
    /// </summary>
    public class GetOrderListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 查询数量
        /// </summary>
        public int Count { get; set; } = 5;
        /// <summary>
        /// 最后一条记录Id
        /// </summary>
        public string CutId { get; set; }
        /// <summary>
        /// 性能诊断标签
        /// </summary>
        public bool _diag { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public int? DataSource { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }
    }

    /// <summary>
    /// 获取订单列表响应
    /// </summary>
    public class GetOrderListResponse : ResponseModel<List<OrderDto>> { }
}