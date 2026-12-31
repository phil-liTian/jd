using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 参数使用类型
    /// </summary>
    public enum ParamsUseType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 普通
        /// </summary>
        [Description("普通")]
        Normal = 1,
        /// <summary>
        /// 商户号
        /// </summary>
        [Description("商户号")]
        MchId = 2,
        /// <summary>
        /// AppId
        /// </summary>
        [Description("AppId")]
        AppId = 3,
    }
}
