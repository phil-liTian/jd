using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 后台券投放状态
    /// </summary>
    [Description("后台券投放状态")]
    public enum MPPutInState : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 全部成功
        /// </summary>
        [Description("全部成功")]
        Success = 1,

        /// <summary>
        /// 部分成功
        /// </summary>
        [Description("部分成功")]
        PartSuccess = 2,

        /// <summary>
        /// 全部失败
        /// </summary>
        [Description("全部失败")]
        AllFail = 3,

        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 4,

        /// <summary>
        /// 待投放
        /// </summary>
        [Description("待投放")]
        Ready = 5,

        /// <summary>
        /// 投放中
        /// </summary>
        [Description("投放中")]
        HaveInHand = 6,

        /// <summary>
        /// 锁定（券模板投放失败则变更为此状态）
        /// </summary>
        [Description("锁定")]
        Lock = 7,

        /// <summary>
        /// 处理失败，BI导出数据失败
        /// </summary>
        [Description("处理失败")]
        ThirdMPFail = 8,

        /// <summary>
        /// 处理中，BI处理中
        /// </summary>
        [Description("处理中")]
        ThirdMPLoading = 9,

        /// <summary>
        /// 待处理，BI待处理
        /// </summary>
        [Description("待处理")]
        ThirdMPWaitLoad = 10
    }
}
