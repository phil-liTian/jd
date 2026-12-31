using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询实时余额结果
    /// </summary>
    public class FundBalanceQueryResult
    {
        /// <summary>
        /// 总剩余金额
        /// </summary>
        public decimal TotalBalance { get; set; }

        /// <summary>
        /// 月收款数据，目前这个金额返回0，暂时还没有解决方案
        /// </summary>
        public MonthBalance MonthBalance { get; set; }

        /// <summary>
        /// 日收款数据，目前这个金额返回0，暂时还没有解决方案
        /// </summary>
        public DayBalance DayBalance { get; set; }

        /// <summary>
        /// 渠道账户明细
        /// </summary>
        public List<ChannelBalance> ChannelBalance { get; set; }
    }

    /// <summary>
    /// 月收款数据
    /// </summary>
    public class MonthBalance
    {
        /// <summary>
        /// 收款数量
        /// </summary>
        public long ReceiptCount { get; set; }

        /// <summary>
        /// 收款金额
        /// </summary>
        public decimal ReciptAmount { get; set; }
    }

    /// <summary>
    /// 日收款数据
    /// </summary>
    public class DayBalance
    {
        /// <summary>
        /// 收款数量
        /// </summary>
        public long ReceiptCount { get; set; }

        /// <summary>
        /// 收款金额
        /// </summary>
        public decimal ReciptAmount { get; set; }
    }

    /// <summary>
    /// 渠道账户数据
    /// </summary>
    public class ChannelBalance
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 自己预计到达时间，这个字段暂时不用
        /// </summary>
        public int TransferDays { get; set; }

        /// <summary>
        /// 对应账号标识
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 银行类型
        /// </summary>
        public BankType BankType { get; set; }

        /// <summary>
        /// 提现对应的银行卡，注意这边的银行卡并不是完整的银行卡
        /// </summary>
        public string BankCardNo { get; set; }

        /// <summary>
        /// 账户余额
        /// </summary>
        public decimal AccountBalance { get; set; }

        /// <summary>
        /// 不可用现金
        /// </summary>
        public decimal PendingAmount { get; set; }

        /// <summary>
        /// 冻结金额
        /// </summary>
        public decimal FreezeAmount { get; set; }

        /// <summary>
        /// 保证金
        /// </summary>
        public decimal DepositAmount { get; set; }

        /// <summary>
        /// 可提现金额
        /// </summary>
        public decimal CanWithdrawAmount { get; set; }

        /// <summary>
        /// 是否可以提现
        /// </summary>
        public bool CanWithdrawal { get; set; }

        /// <summary>
        /// 是否能获取余额
        /// </summary>
        public bool CanGetAmount { get; set; }

        /// <summary>
        /// 是否能获取资金明细
        /// </summary>
        public bool CanGetFundDetail { get; set; }

        /// <summary>
        /// 显示资金卡片文字内容，当前判断逻辑为无法获取资金明细的时候，显示此文案
        /// </summary>
        public string Remark { get; set; }

        #region 商圈收付通新增字段
        /// <summary>
        /// 是否能获取收款详情
        /// </summary>
        public bool CanGetPaymentDetail { get; set; }
        /// <summary>
        /// 是否能获取到账金额
        /// </summary>
        public bool CanGetReceivedAmount { get; set; }
        /// <summary>
        /// 到账金额
        /// </summary>
        public decimal ReceivedAmount { get; set; }
        /// <summary>
        /// 是否能获取手续费账单
        /// </summary>
        public bool CanGetInvoiceDetail { get; set; }

        #endregion
        /// <summary>
        /// 是否能获取资金出境详情
        /// </summary>
        public bool CanGetFundOverseaDetail { get; set; }
        /// <summary>
        /// 可出境金额
        /// </summary>
        public decimal FundOverseaAmount { get; set; }


    }
}
