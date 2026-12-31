
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Service.Client
{
    internal class APIUrl
    {
        #region 业务资金预操作
        /// <summary>
        /// 业务资金预操作
        /// </summary>
        internal const string Pre = "MallSettlement/Pre";

        #endregion

        #region 业务资金确认操作
        /// <summary>
        /// 业务资金确认操作
        /// </summary>
        internal const string Ensure = "MallSettlement/Ensure";

        #endregion
        #region 获取业务资金
        /// <summary>
        /// 获取业务资金
        /// </summary>
        internal const string GetCashPoolMoney = "MallSettlement/GetCashPoolMoney";

        #endregion
    }
}
