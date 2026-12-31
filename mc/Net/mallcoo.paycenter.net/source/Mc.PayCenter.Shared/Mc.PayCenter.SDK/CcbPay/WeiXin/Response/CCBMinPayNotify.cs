using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CcbPay
{

    public class CCBMinPayNotify : IPayNotify
    {
        /// <summary>
        /// 商户柜台代码
        /// </summary>
        [HttpParam("POSID")]
        public string POSID { get; set; }

        /// <summary>
        /// 分行代码
        /// </summary>
        [HttpParam("BRANCHID")]
        public string BRANCHID { get; set; }
        /// <summary>
        /// 定单号 
        /// </summary>
        [HttpParam("ORDERID")]
        public string ORDERID { get; set; }

        /// <summary>
        /// 付款金额
        /// </summary>
        [HttpParam("PAYMENT")]
        public string PAYMENT { get; set; }
        /// <summary>
        /// 币种
        /// </summary>
        [HttpParam("CURCODE")]
        public string CURCODE { get; set; }

        /// <summary>
        /// 备注一
        /// </summary>
        [HttpParam("REMARK1")]
        public string REMARK1 { get; set; }
        /// <summary>
        /// 备注二
        /// </summary>
        [HttpParam("REMARK2")]
        public string REMARK2 { get; set; }

        /// <summary>
        /// 账户类型
        /// </summary>
        [HttpParam("ACC_TYPE")]
        public string ACC_TYPE { get; set; }
        /// <summary>
        /// 成功标志 CHAR(1) 成功－Y，失败－N
        /// </summary>
        [HttpParam("SUCCESS")]
        public string SUCCESS { get; set; }

        /// <summary>
        /// 商户柜台代码
        /// </summary>
        [HttpParam("TYPE")]
        public string TYPE { get; set; }
        /// <summary>
        /// Referer 信息 
        /// </summary>
        [HttpParam("REFERER")]
        public string REFERER { get; set; }

        /// <summary>
        ///  客户端
        /// </summary>
        [HttpParam("CLIENTIP")]
        public string CLIENTIP { get; set; }
        /// <summary>
        ///  系统记账日期
        /// </summary>
        [HttpParam("ACCDATE")]
        public string ACCDATE { get; set; }

        /// <summary>
        ///  支付账户信息
        /// </summary>
        [HttpParam("USRMSG")]
        public string USRMSG { get; set; }



        /// <summary>
        ///  分期期数
        /// </summary>
        [HttpParam("INSTALLNUM")]
        public string INSTALLNUM { get; set; }
        /// <summary>
        ///   客户加密信息
        /// </summary>
        [HttpParam("USRINFO")]
        public string USRINFO { get; set; }

        /// <summary>
        ///   数字签名
        /// </summary>
        [HttpParam("SIGN")]
        public string SIGN { get; set; }


        public PaymentNotify ToPaymentNotify(int channel)
        {
            var notify = new PaymentNotify
            {
                AccountVersion = 0,
                Buyer = "",
                Channel = channel,
                OutTradeNo = ORDERID,
                SellerId = "",
                TimeEnd = DateTime.Now,
                TradeState = SUCCESS,
                TransactionId = ORDERID,
            };
            notify.AccountVersion = GetAccountVersion();
            DateTime time;
            if (DateTime.TryParse(ACCDATE, out time))
                notify.TimeEnd = time;
            return notify;
        }

        public int GetAccountVersion()
        {
            var version = 0;
            if (int.TryParse(REMARK1, out version))
                return version;
            return version;
        }


        public string GetOutTradeNo()
        {
            return ORDERID;
        }

        public decimal GetAmount()
        {
            return Convert.ToDecimal(PAYMENT);
        }
    }
}
