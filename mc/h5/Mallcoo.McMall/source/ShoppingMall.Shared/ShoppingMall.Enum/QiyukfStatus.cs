using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 客服开启状态
    /// The status of customer service. Open:0  Close:1
    /// </summary>
    public enum CustomerServiceStatus
    {
        /// <summary>
        /// 开启微信小程序客服 open|1 
        /// </summary>
        Open = 1,
        /// <summary>
        /// 关闭close|2
        /// </summary>
        Close = 2,

        /// <summary>
        /// 企业微信客服
        /// </summary>
        QyWx=3,
    }
}
