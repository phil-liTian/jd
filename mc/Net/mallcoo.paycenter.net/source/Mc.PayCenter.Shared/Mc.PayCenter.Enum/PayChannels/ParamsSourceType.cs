using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 文件类型
    /// </summary>
    public enum ParamsSourceType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 文本框
        /// </summary>
        [Description("文本框")]
        Text = 1,
        /// <summary>
        /// 证书文件
        /// </summary>
        [Description("证书文件")]
        Cert = 2,//
        /// <summary>
        /// 是否选项
        /// </summary>
        [Description("是否选项")]
        ListBool = 3,
        /// <summary>
        /// 带数据源的列表
        /// </summary>
        [Description("带数据源的列表")]
        List = 4,
    }
}
