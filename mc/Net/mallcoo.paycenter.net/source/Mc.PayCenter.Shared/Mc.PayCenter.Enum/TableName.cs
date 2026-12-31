using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    [Description("日志表名")]
    public enum TableName:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 应用账号
        /// </summary>
        [Description("应用账号")]
        AppAccount = 1,

        /// <summary>
        /// 商场账号
        /// </summary>
        [Description("商场账号")]
        MallAccount = 2,

        /// <summary>
        /// 商场应用账号
        /// </summary>
        [Description("商场应用账号")]
        MallAppAccount = 3,

       
    }
}
