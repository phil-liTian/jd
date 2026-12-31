using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1.Stocks
{
    /// <summary>
    /// 批次列表接口返回
    /// </summary>
    public class StockListResponse : BaseResponse
    {
        /// <summary>
        /// 命中查询条件总数量
        /// </summary>
        public long total_count { get; set; }
        /// <summary>
        /// 批次详情
        /// </summary>
        public List<StockEntity> data { get; set; }
        /// <summary>
        /// 当前页容量
        /// </summary>
        public int limit { get; set; }
        /// <summary>
        /// 当前页码
        /// </summary>
        public int offset { get; set; }
    }
}
