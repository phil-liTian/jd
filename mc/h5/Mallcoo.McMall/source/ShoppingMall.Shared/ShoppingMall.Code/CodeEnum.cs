using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Code
{
    /// <summary>
    /// 范围：9800 - 10000
    /// </summary>
    public enum CodeEnum
    {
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
        /// 数据异常 | 8
        /// </summary>
        [Description("数据异常")]
        DataIsError = 8,

        #region Shopping.Servie 10000 - 11000 

        #region Order/ReturnOrder 10000 - 10100

        #endregion

        #region Product 10100 - 10200

        #endregion

        #endregion

        /// <summary>
        /// 验签失败 | 7
        /// </summary>
        [Description("验签失败")]
        SignFailed = 9800,
    }
}
