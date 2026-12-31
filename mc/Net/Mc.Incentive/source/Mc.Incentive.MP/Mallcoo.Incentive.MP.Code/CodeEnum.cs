using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Code
{
    /// <summary>
    /// 错误Code
    /// </summary>
    public enum CodeEnum : int
    {
        #region 基础Code

        /// <summary>
        /// 未知异常 | -1
        /// </summary>
        [Description("未知异常")]
        Error = -1,
        /// <summary>
        /// 失败 | 0
        /// </summary>
        [Description("失败")]
        Fail = 0,
        /// <summary>
        /// 成功 | 1
        /// </summary>
        [Description("成功")]
        Success = 1,
        /// <summary>
        /// 参数异常 | 2
        /// </summary>
        [Description("参数异常")]
        ParamsError = 2,
        /// <summary>
        /// 重复提交数据 | 3
        /// </summary>
        [Description("重复提交数据")]
        RepeatSubmit = 3,
        /// <summary>
        /// 请填写完整信息 | 4
        /// </summary>
        [Description("请填写完整信息")]
        MessageIsNotFull = 4,
        /// <summary>
        /// 配置错误 | 5
        /// </summary>
        [Description("配置错误")]
        ConfigIsError = 5,
        /// <summary>
        /// 暂无数据 | 6
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,
        /// <summary>
        /// 接口超时 | 7
        /// </summary>
        [Description("接口超时")]
        TimeOut = 7,
        /// <summary>
        /// 订单已经被其他用户使用 | 8
        /// </summary>
        [Description("订单已经被其他用户使用")]
        OrderIsUsedByOtherUsers = 8,
        /// <summary>
        /// 单据执行中 | 9
        /// </summary>
        [Description("单据执行中")]
        OrderIsProcess = 9,

        #endregion
    }
}
