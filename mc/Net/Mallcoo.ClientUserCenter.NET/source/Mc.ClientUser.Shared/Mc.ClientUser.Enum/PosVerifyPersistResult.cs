using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// POS 验真结果入库快照（CsTicketBonus / PosTicketBonus）。
    /// 与运行时 PosSalesVerifyResult 对应；NotVerified 覆盖非商场小票与总开关关闭未调用。
    /// Fail + IsForceSubmit=true 表示验真未过但强制放行。
    /// </summary>
    public enum PosVerifyPersistResult
    {
        /// <summary>未调用验真（非商场小票 / 总开关关闭）</summary>
        [Description("未验真")]
        NotVerified = 0,

        /// <summary>验真通过</summary>
        [Description("通过")]
        Pass = 1,

        /// <summary>业务失败（查无销售等）；若 IsForceSubmit 则为强制放行</summary>
        [Description("失败")]
        Fail = 2,

        /// <summary>验真服务异常（成功路径一般不会落此值）</summary>
        [Description("异常")]
        Exception = 3
    }
}
