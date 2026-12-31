using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ReturnRemarkRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 退款单Id
        /// </summary>
        public long ReturnOrderId { get; set; }

        /// <summary>
        /// 下线处理方式
        /// </summary>
        public string DealMethod { get; set; }

        /// <summary>
        /// 下线处理时间
        /// </summary>
        public DateTime DealTime { get; set; }
    }
}
