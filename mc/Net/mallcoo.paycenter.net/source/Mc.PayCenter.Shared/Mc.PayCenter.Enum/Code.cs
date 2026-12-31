using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    public enum Code
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = -1,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure = 2,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        ParameterError = 3,

        /// <summary>
        /// 应用编号重复
        /// </summary>
        [Description("应用编号重复")]
        AppAccountRepeat = 300,

        /// <summary>
        /// 商场账号重复
        /// </summary>
        [Description("商场账号重复")]
        MallAccountRepeat = 301,

        /// <summary>
        /// 商场应用账号重复
        /// </summary>
        [Description("商场应用账号重复")]
        MallAppAccountRepeat = 302,
    }
}
