using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 补差数据的状态
    /// </summary>
    public enum SubsidyDataStatus
    {
        /// <summary>
        /// 尚未开始补差
        /// </summary>
        [Description("尚未开始补差")]
        None = 0,

        /// <summary>
        /// 等待补差信息填入中,使用异步补差的时候会用到
        /// </summary>
        [Description("等待补差信息填入中,使用异步补差的时候会用到")]
        WaitData = 1,

        /// <summary>
        /// 数据准备完成
        /// </summary>
        [Description("数据准备完成")]
        DataComplete = 2,

        /// <summary>
        /// 补差中
        /// </summary>
        [Description("补差中")]
        Processing = 3,

        /// <summary>
        /// 补差完成
        /// </summary>
        [Description("补差完成")]
        Complete = 4,

        /// <summary>
        /// 资金不够
        /// </summary>
        [Description("结算中心资金不足")]
        FundNotEnough = 5,

        /// <summary>
        /// 补差失败,
        /// </summary>
        [Description("补差失败")]
        Fail = 6,

        /// <summary>
        /// 资金占用回滚
        /// </summary>
        [Description("资金占用回滚")]
        FundRoolBack = 7,

        /// <summary>
        /// 转出余额不足
        /// </summary>
        [Description("转出余额不足")]
        TransferAmountNotEnough = 8,


    }
}
