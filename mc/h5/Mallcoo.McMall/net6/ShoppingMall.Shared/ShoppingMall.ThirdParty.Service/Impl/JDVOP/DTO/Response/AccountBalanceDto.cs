using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 账户信息
    /// </summary>
    public class AccountBalanceDto
    {

        /// <summary>
        /// 	商城账期信息
        /// </summary>
        public DebtBalanceInfo debtBalanceInfo { get; set; }

        /// <summary>
        /// 金采信息
        /// </summary>
        public GeiousInfo geiousInfo { get; set; }
        /// <summary>
        /// 	账户余额信息
        /// </summary>
        public BalanceInfo balanceInfo { get; set; }
    }

    /// <summary>
    /// 	账户余额信息
    /// </summary>
    public class BalanceInfo
    {
        /// <summary>
        /// 	账户余额
        /// </summary>
        public decimal remainLimit { get; set; }
    }

    /// <summary>
    /// 金采信息
    /// </summary>
    public class GeiousInfo
    {

        /// <summary>
        /// 待还款总额
        /// </summary>
        public decimal geiousDebtSumAmt { get; set; }

        /// <summary>
        /// 授信额度
        /// </summary>
        public decimal geiousCreditLimit { get; set; }

        /// <summary>
        /// 违约金总额
        /// </summary>
        public decimal geiousPenaltySumAmt { get; set; }

        /// <summary>
        /// 可用额度
        /// </summary>
        public decimal geiousRemainLimit { get; set; }
    }

    /// <summary>
    /// 商城账期信息
    /// </summary>

    public class DebtBalanceInfo
    {
        /// <summary>
        /// 账期余额
        /// </summary>
        public decimal deptRemainLimit { get; set; }
    }
}
