using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取退款单下线处理内容
    /// </summary>
    public class GetRefundRemarkDomain
    {
        /// <summary>
        /// 下线处理方式
        /// </summary>
        public string DealMethod { get; set; }

        /// <summary>
        /// 下线处理时间
        /// </summary>
        public string DealTime { get; set; }
    }
}
