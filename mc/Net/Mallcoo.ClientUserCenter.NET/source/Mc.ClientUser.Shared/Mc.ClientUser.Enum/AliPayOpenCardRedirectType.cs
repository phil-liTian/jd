using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 支付宝开卡完成跳转链接类型
    /// </summary>
    public enum AliPayOpenCardRedirectType
    {
        /// <summary>
        /// 支付宝卡列表
        /// </summary>
        CardList=1,
        /// <summary>
        /// 支付宝卡详情
        /// </summary>
        CardDetail=2,
        /// <summary>
        /// 自定义链接
        /// </summary>
        DiyUrl=3
    }
}
