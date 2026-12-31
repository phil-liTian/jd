using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Code
{
    /// <summary>
    /// 消费积分（2101-2150）
    /// </summary>
    public enum ConsumeCodeEnum
    {
        /// <summary>
        /// 消费记录已经积分
        /// </summary>
        [Description("消费记录已经积分")]
        ConsumeHasBonus = 2101,
        /// <summary>
        /// 消费积分记录不存在
        /// </summary>
        [Description("消费积分记录不存在")]
        ConsumeIsNo = 2102,
        /// <summary>
        /// 消费记录已经被他人积分
        /// </summary>
        [Description("消费记录已经被他人积分")]
        ConsumeHasBonusByOther = 2103,
        /// <summary>
        /// 消费时间不能晚于当前时间
        /// </summary>
        [Description("消费时间不能晚于当前时间")]
        ConsumeTimeNotGtCurrentTime=2104,
        /// <summary>
        /// 消费金额最多支持99999999
        /// </summary>
        [Description("消费金额最多支持99999999")]
        ConsumeAmountExceedMax = 2105,

        /// <summary>
        /// 消费时间超出有效期
        /// </summary>
        [Description("消费时间超出有效期")]
        ConsumeTimeBeforeConsumeDay = 2106,

        /// <summary>
        /// 存在没有完成的退单
        /// </summary>
        [Description("存在没有完成的退单")]
        HasNoEndReturnOrder = 3101,
        /// <summary>
        /// 消费积分退货锁定
        /// </summary>
        [Description("消费积分退货锁定")]
        ConBonusReturnIsLock = 3102,
        /// <summary>
        /// 需要补消费积分差值
        /// </summary>
        [Description("需要补消费积分差值")]
        BonusNeedDifference = 3103,
        /// <summary>
        /// 超过可退金额
        /// </summary>
        [Description("超过可退金额")]
        ReturnAmountNotEnough = 3104,
        /// <summary>
        /// 退单已完成
        /// </summary>
        [Description("重复提交退单")]
        ReturnOrderIsSuccess = 3105,
        /// <summary>
        /// 消费已参与满赠
        /// </summary>
        [Description("消费已参与满赠")]
        ConBonusExistFullGift = 3106,
        /// <summary>
        /// 此消费已退完
        /// </summary>
        [Description("此消费已退完")]
        ConsumeOrderIsSuccess = 3107,
    }
}
