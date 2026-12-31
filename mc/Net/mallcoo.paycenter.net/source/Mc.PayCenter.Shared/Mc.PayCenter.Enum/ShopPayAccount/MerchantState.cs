using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    public enum MerchantState
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        [Description("资料校验中")]
        Checking =10,
        /// <summary>
        ///待账户验证ACCOUNT_NEED_VERIFY
        /// </summary>
        [Description("待账户验证")]
        AccountNeedVerify = 20,
        /// <summary>
        ///审核中AUDITING
        /// </summary>
        [Description("审核中")]
        Auditing = 30,
        /// <summary>
        ///已驳回
        /// </summary>
        [Description("已驳回")]
        Rejected = 40,
        /// <summary>
        ///待签约
        /// </summary>
        [Description("待签约")]
        NeedSign = 50,
        /// <summary>
        ///完成
        /// </summary>
        [Description("完成")]
        Finish = 60,
        /// <summary>
        ///已冻结
        /// </summary>
        [Description("已冻结")]
        Frozen = 70,
        /// <summary>
        ///已作废
        /// </summary>
        [Description("已作废")]
        Canceled = 71,


        #region 京东聚合支付商户状态枚举

        /// <summary>
        /// 京东已提交
        /// </summary>
        [Description("已提交")]
        JdCommit = 75,

        /// <summary>
        /// 京东未完成
        /// </summary>
        [Description("未完成")]
        INIT = 80,

        /// <summary>
        /// 京东未通过,即驳回
        /// </summary>
        [Description("未通过")]
        NOTPASS = 90,
        /// <summary>
        /// 京东未审核
        /// </summary>
        [Description("未审核")]
        NOTAUDIT = 100,
        /// <summary>
        /// 京东通道审核中
        /// </summary>
        [Description("通道审核中")]
        WAITCHANNELAUDIT = 110,
        /// <summary>
        /// 驳回再提交
        /// </summary>
        [Description("驳回再提交")]
        REJECT_AND_RESUBMIT = 120,
        /// <summary>
        /// 待商户打款认证
        /// </summary>
        [Description("待商户打款认证")]
        CERTIFICATION_TO_BE_PAID = 130,
        /// <summary>
        /// 实名审核中
        /// </summary>
        [Description("实名审核中")]
        AUTH_AUDIT = 140,
        /// <summary>
        /// 待商户签约
        /// </summary>
        [Description("待商户签约")]
        CONTRACT_TO_BE_CONFIRMED = 150,
        /// <summary>
        /// 待微信实名认证
        /// </summary>
        [Description("待微信实名认证")]
        WaitAuthorized = 160,
        /// <summary>
        /// 京东审核中
        /// </summary>
        [Description("审核中")]
        JdAuditing = 190,
        /// <summary>
        /// 京东已通过
        /// </summary>
        [Description("已通过")]
        PASS = 200,
        #endregion
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        UnKnown = 210,
    }
}
