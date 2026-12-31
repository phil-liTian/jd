using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Request_Model
{
    /// <summary>
    /// 获取活动订单列表
    /// </summary>
    public class GetOrderListRequest : PageBaseRequestModel
    {
        /// <summary>
        /// 关键字查询
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 订单开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 订单结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 查询类型【0、全部；1、待支付；2、报名成功；3、退款[已退款、退款中、退款失败、退款待审核]】
        /// </summary>
        public int SearchType { get; set; } = 0;
    }
}
