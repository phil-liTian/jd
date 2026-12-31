using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract.Request
{
    /// <summary>
    /// 获取全局限量购机会型活动请求参数
    /// </summary>
    public class GetQuotaChanceInfoListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 营销活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否分页
        /// </summary>
        public bool paging { get; set; }

        /// <summary>
        /// pageIndex
        /// </summary>
        public int? pageIndex { get; set; }
        /// <summary>
        /// pageSize
        /// </summary>
        public int? pageSize { get; set; }
    }
}
