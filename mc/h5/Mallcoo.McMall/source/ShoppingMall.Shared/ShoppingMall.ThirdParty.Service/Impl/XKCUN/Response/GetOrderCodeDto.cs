using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 订单券码
    /// </summary>
    public class GetOrderCodeDto
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 券码url
        /// </summary>
        public string code_url { get; set; }

        /// <summary>
        /// 核销状态：0=未核销，1=已核销，2=已退款
        /// </summary>
        public int check_status { get; set; }

        /// <summary>
        /// 是否申请售后(0未申请 10退货退款 20换货 30退款 )
        /// </summary>
        public int is_refund { get; set; }

        /// <summary>
        /// 核销开始时间
        /// </summary>
        public long start_time { get; set; }

        /// <summary>
        /// 核销结束时间
        /// </summary>
        public long end_time { get; set; }
    }
}
