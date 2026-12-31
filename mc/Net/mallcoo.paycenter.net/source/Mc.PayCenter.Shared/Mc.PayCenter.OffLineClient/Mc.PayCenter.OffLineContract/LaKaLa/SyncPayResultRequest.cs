using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.OffLineContract.LaKaLa
{
    /// <summary>
    /// 同步支付结果参数
    /// </summary>
    public class SyncPayResultRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [Required(ErrorMessage = "订单号不能为空")]
        public string OrderId { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        [Range(0,int.MaxValue,ErrorMessage = "支付金额不能为负数")]
        public int PaymentAmount { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 支付渠道1.支付宝 2.微信支付 3.会员付 4.预付卡
        /// </summary>
        public int PayMethod { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        [Required(ErrorMessage = "交易流水号不能为空")]
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易类型1.银行卡 2.现金 3.扫码支付（收款码）4.扫码支付（扫一扫）
        /// </summary>
        [Range(1,4,ErrorMessage = "交易类型不在取值范围内")]
        public int PayType { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderId;
        }
    }
}
