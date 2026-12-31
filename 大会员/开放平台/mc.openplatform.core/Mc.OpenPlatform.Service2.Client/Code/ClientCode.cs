using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service2.Code
{
    /// <summary>
    /// 接口客户端代码
    /// </summary>
    [Description("接口客户端代码")]
    public enum ClientCode : int
    {
        #region 公用
        /// <summary>
        /// 接口超时
        /// </summary>
        [Description("接口超时")]
        Overtime = -2,
        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 参数异常
        /// </summary>
        [Description("参数异常")]
        ParamsError = 2,

        /// <summary>
        /// 重复提交数据
        /// </summary>
        [Description("重复提交数据")]
        RepeatSubmit = 3,

        /// <summary>
        /// 请填写完整信息
        /// </summary>
        [Description("请填写完整信息")]
        MessageIsNotFull = 4,

        /// <summary>
        /// 配置错误
        /// </summary>
        [Description("配置错误")]
        ConfigIsError = 5,

        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,

        /// <summary>
        /// 开发者基础信息为空
        /// </summary>
        [Description("开发者基础信息为空")]
        BasicInfoIsNull = 7,

        #endregion
    }
}
