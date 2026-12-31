using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 订单流程类型
    /// </summary>
    public enum OrderFlowType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None =0,
        /// <summary>
        /// 正常流程
        /// </summary>
        [Description("正常流程")]
        Normal =1,
        /// <summary>
        /// 异常流程
        /// </summary>
        [Description("异常流程")]
        Exception =2,
    }
}
