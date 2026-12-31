using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    ///聚合验证状态
    /// </summary>
    public enum JdAVerifyState
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 未申请
        /// </summary>
        [Description("未申请")]
        WaitApply = 10,
        /// <summary>
        /// 已提交
        /// </summary>
        [Description("已提交")]
        JdCommit = 11,
        /// <summary>
        /// 未完成
        /// </summary>
        [Description("未完成")]
        Init = 12,
        /// <summary>
        /// 已申请
        /// </summary>
        [Description("已申请")]
        Applying = 15,
        /// <summary>
        /// 京东未通过,即驳回
        /// </summary>
        [Description("未通过")]
        NotPass = 16,
        /// <summary>
        /// 京东未审核
        /// </summary>
        [Description("未审核")]
        NotAudit = 17,
        /// <summary>
        /// 京东通道审核中
        /// </summary>
        [Description("通道审核中")]
        ChannelAuditing = 18,
        /// <summary>
        /// 实名审核中
        /// </summary>
        [Description("实名审核中")]
        AuthAudit = 19,
        /// <summary>
        /// 待商户打款认证
        /// </summary>
        [Description("待商户打款认证")]
        VerifyAmount = 20,
        /// <summary>
        /// 待商户签约
        /// </summary>
        [Description("待商户签约")]
        ContractConfirmed = 30,

        /// <summary>
        /// 待微信实名认证
        /// </summary>
        [Description("待微信实名认证")]
        WaitAuthorized = 31,
        /// <summary>
        /// 签约失败
        /// </summary>
        [Description("签约失败")]
        SignFail = 40,
        /// <summary>
        /// 京东审核中
        /// </summary>
        [Description("审核中")]
        JdAuditing = 49,
        /// <summary>
        /// 京东已通过
        /// </summary>
        [Description("已通过")]
        Pass = 50,

       
    }
}
