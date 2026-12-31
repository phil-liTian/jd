using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Code
{
    /// <summary>
    /// 积分服务异常编码（2000-2050）
    /// </summary>
    public enum BonusCodeEnum
    {
        /// <summary>
        /// 积分失败
        /// </summary>
        [Description("积分失败")]
        Fail = 2001,
        /// <summary>
        /// 积分策略不存在
        /// </summary>
        [Description("积分策略不存在")]
        NoBobusTactic = 2002,
        /// <summary>
        /// 积分超过上限
        /// </summary>
        [Description("积分超过上限")]
        AboveLimit = 2003,
        /// <summary>
        /// 积分值错误
        /// </summary>
        [Description("积分值错误")]
        BonusValueError = 2004,
        /// <summary>
        /// 积分不足
        /// </summary>
        [Description("积分不足")]
        BonusLessError = 2005,
        /// <summary>
        /// 回滚积分原单不存在
        /// </summary>
        [Description("回滚积分原单不存在")]
        BonusRollBackNotExist = 2006,
        /// <summary>
        /// 积分历史记录不存在
        /// </summary>
        [Description("积分历史记录不存在")]
        BonusHistoryUserNotExist =2007

    }
}
