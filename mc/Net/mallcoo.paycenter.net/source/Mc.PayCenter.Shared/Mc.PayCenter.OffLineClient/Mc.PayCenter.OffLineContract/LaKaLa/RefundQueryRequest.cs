using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.OffLineContract.LaKaLa
{
    /// <summary>
    /// 退款查询参数
    /// </summary>
    public class RefundQueryRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundId { get; set; }
        /// <summary>
        /// 开始创建时间
        /// </summary>
        public DateTime? SearchStartTime { get; set; }
        /// <summary>
        /// 结束创建时间
        /// </summary>
        public DateTime? SearchEndTime { get; set; }
        /// <summary>
        /// 退款流水号
        /// </summary>
        public string ReturnId  { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        public string PosId { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevlopShopId { get; set; }
        /// <summary>
        /// 退款状态（1.待退款 2.已退款 3.已取消）
        /// </summary>
        public int Statues { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 最小ID
        /// </summary>
        public string MinId { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return PosId;
        }
    }
    /// <summary>
    /// 退款查询响应
    /// </summary>
    public class RefundQueryResponse
    {
        /// <summary>
        /// 总条数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 数据列表
        /// </summary>
        public List<RefundInfo> Data { get; set; } 
    }
    /// <summary>
    /// 退款信息
    /// </summary>
    public class RefundInfo
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 外部退款单号
        /// </summary>
        public string OutRefundId { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public int RefundAmount { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 退款流水号
        /// </summary>
        public string ReturnId { get; set; }             
        /// <summary>
        /// 终端号
        /// </summary>
        public string PosId { get; set; }                  
        /// <summary>
        /// 收银员
        /// </summary>
        public string CashierId { get; set; }
        /// <summary>
        /// 退款方式 （1.原路 2.现金）
        /// </summary>
        public int ReturnMethod { get; set; }
        /// <summary>
        /// 退款状态（1.待退款 2.已退款 3.已取消）
        /// </summary>
        public int Statues { get; set; }                    
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevlopShopId { get; set; }
    }
}
