using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 查询结果状态
    /// 0：物流单暂无结果， 
    /// 1：查询成功， 
    /// 2：接口出现异常，
    /// 3：重复订阅，
    /// 4：非法的订阅者，
    /// 5：快递公司错误，
    /// 6：订阅数据异常
    /// </summary>
    public enum ExpressCheckStatus
    {
        /// <summary>
        /// 物流单暂无结果 | 0
        /// </summary>
        NoResults = 0,

        /// <summary>
        /// 查询成功 | 1
        /// </summary>
        Successed = 1,

        /// <summary>
        /// 接口出现异常 | 2
        /// </summary>
        InterfaceException = 2,

        /// <summary>
        /// 重复订阅 | 3
        /// </summary>
        ReCommit = 3,

        /// <summary>
        /// 非法的订阅者 | 4
        /// </summary>
        ErrorKey = 4,

        /// <summary>
        /// 快递公司错误 | 5
        /// </summary>
        ErrorExpressCompany = 5,

        /// <summary>
        /// 订阅数据异常 | 6
        /// </summary>
        ErrorSubscribeData = 6
    }
}
