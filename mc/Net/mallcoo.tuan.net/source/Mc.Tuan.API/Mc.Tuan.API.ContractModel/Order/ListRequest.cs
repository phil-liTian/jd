using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 订单列表查询请求
    /// </summary>
    public class ListRequest : UserRequestBase
    {
        /// <summary>
        /// 查询数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 最后一条记录创建时间戳
        /// </summary>
        public long LastRecordCreateTimestamp { get; set; }
        /// <summary>
        /// 性能诊断标签
        /// </summary>
        public bool _diag { get; set; }
    }

    /// <summary>
    /// 订单列表查询请求
    /// </summary>
    public class ListRequestById : UserRequestBase
    {
        /// <summary>
        /// 查询数量
        /// </summary>
        public int Count { get; set; }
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
}
