using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 导入支付数据状态
    /// </summary>
    public enum ImportDataState
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None=0,
        /// <summary>
        /// 待处理
        /// </summary>
        [Description("待处理")]
        PreProcess =1,
        /// <summary>
        /// 处理完成
        /// </summary>
        [Description("处理完成")]
        Success =2,
        /// <summary>
        /// 处理失败
        /// </summary>
        [Description("处理失败")]
        Failed = 3,
    }
}
