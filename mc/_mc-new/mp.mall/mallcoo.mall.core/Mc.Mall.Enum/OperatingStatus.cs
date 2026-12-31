
using System.ComponentModel;
namespace Mc.Mall.Enum

{
    /// <summary>
    /// 营业状态
    /// </summary>
    public enum  OperatingStatus
    {
        /// <summary>
        /// 营业中|1
        /// </summary>
        [Description("营业中")]
        Open = 1,

        /// <summary>
        /// 停止营业|2
        /// </summary>
        [Description("停止营业")]
        Close = 2,

        /// <summary>
        /// 装修中|3
        /// </summary>
        [Description("装修中")]
        Decorating = 3,

        /// <summary>
        /// 即将开业|4
        /// </summary>
        [Description("即将开业")]
        OpenSoon = 4



    }
}
