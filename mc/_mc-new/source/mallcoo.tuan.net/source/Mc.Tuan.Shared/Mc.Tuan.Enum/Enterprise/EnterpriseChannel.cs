using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 企微渠道
    /// </summary>
    public enum EnterpriseChannel
    {
        /// <summary>
        /// 0-初始化 1-激活 2-未激活
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WeChat = 1,
    }
}
