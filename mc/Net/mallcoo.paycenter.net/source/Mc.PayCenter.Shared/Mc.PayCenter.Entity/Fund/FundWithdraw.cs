using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 提现记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundWithdraw : IEntity<String>
    {
        /// <summary>
        /// 提现单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 提现商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 微信提现订单号
        /// </summary>
        public string WithdrawNo { get; set; }

        /// <summary>
        /// 银行类型
        /// </summary>
        public BankType BankType { get; set; }

        /// <summary>
        /// 提现时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime WithdrawDate { get; set; }

        /// <summary>
        /// 提现金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 提现手续费
        /// </summary>
        public decimal Fee { get; set; }

        /// <summary>
        /// 银行卡号
        /// </summary>
        public string BankCardNo { get; set; }

        /// <summary>
        /// 提现状态，注意这个状态是提现的状态，并非是实际业务返回的状态
        /// </summary>
        public FundWithdrawStatus State { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailDescription { get; set; }

        /// <summary>
        /// 提现附言
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 提现业务单号
        /// </summary>
        public string BussinessNo { get; set; }
    }
}
