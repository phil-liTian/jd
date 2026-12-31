using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 日志类型
    /// </summary>
    [Description("日志类型")]
    public enum HttpType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 补差
        /// </summary>
        [Description("补差")]
        Subsidy = 1,

        /// <summary>
        /// 补差查询
        /// </summary>
        [Description("补差查询")]
        SubsidyQuery = 2,

        /// <summary>
        /// 分账
        /// </summary>
        [Description("分账")]
        Sharing = 3,

        /// <summary>
        /// 分账查询
        /// </summary>
        [Description("分账查询")]
        SharingQuery = 4,

        /// <summary>
        /// 提现
        /// </summary>
        [Description("提现")]
        Withdraw = 5,

        /// <summary>
        /// 提现查询
        /// </summary>
        [Description("提现查询")]
        WithdrawQuery = 6,
    }
}
