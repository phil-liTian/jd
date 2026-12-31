using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.SDK.ChannelPay
{
    /// <summary>
    /// url 配置
    /// </summary>
    public static class UrlConfig
    {

        /// <summary>
        /// 获取通联账号余额
        /// </summary>

        public static string GetAllInPayBalance = "sharing/balanceQuery";

        /// <summary>
        /// 转账
        /// </summary>

        public static string Transfer = "sharing/doTransfer";

        /// <summary>
        /// 转账查询
        /// </summary>

        public static string TransferQuery = "sharing/transferQuery";


        /// <summary>
        /// 提现
        /// </summary>
        public static string FundWithdraw = "sharing/doDraw";

        /// <summary>
        /// 提现查询
        /// </summary>
        public static string FundWithdrawQuery = "sharing/drawQuery";
    }
}
