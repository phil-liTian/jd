using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    /// <summary>
    /// 申请单维度售后退款完成消息Model
    /// </summary>
    public class RequestNoteRefundCompleteModel
    {
        public string CustomerId { get; set; }

        public string KaApplyId { get; set; }

        public string ModifyDate { get; set; }

        public string OrderId { get; set; }

        public decimal RefundAmount { get; set; }

        /// <summary>
        /// 退款明细
        /// </summary>
        public List<RequestNoteRefundDetailModel> RefundDetail { get; set; }

        /// <summary>
        /// 退款涉及到的⽀付信息
        /// </summary>
        public List<RefundPaymentInfoModel> RefundPaymentInfos { get; set; }

        /// <summary>
        /// 退款涉及到的商品信息
        /// </summary>
        public List<RefundWaresInfoModel> RefundWaresInfos { get; set; }

    }

    public class RequestNoteRefundDetailModel
    {
        public string Id { get; set; }

        public string Payid { get; set; }

        /// <summary>
        /// 退款⾦额
        /// </summary>
        public decimal RefundAmount { get; set; }

        /// <summary>
        /// 退款银⾏名称（⼯商银⾏，招商银⾏等）
        /// </summary>
        public string RefundJdBankName { get; set; }

        /// <summary>
        /// 退款平台编号（⽀付枚举值）
        /// </summary>
        public string RefundJdBankId { get; set; }

        /// <summary>
        /// 申请类型
        /// </summary>
        public int RefundType { get; set; }

        /// <summary>
        /// 公司转账银⾏简码id
        /// </summary>
        public int SimpleCodeBankId { get; set; }
    }

    public class RefundPaymentInfoModel
    {
        /// <summary>
        /// 混合⽀付必填（B中台的⽀付类型）
        /// kaPayFlag 混合⽀付必填 （个⼈/企业）
        /// </summary>
        public int B2bPayType { get; set; }

        public string Id { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public int PayEnum { get; set; }

        /// <summary>
        /// ⽀付单号
        /// </summary>
        public string PayId { get; set; }

        public string PayTime { get; set; }

        /// <summary>
        /// ⽀付类型
        /// </summary>
        public int PayType { get; set; }

        public string RefundId { get; set; }

        /// <summary>
        /// 退款明细单编号
        /// </summary>
        public string RefundSourceId { get; set; }

        /// <summary>
        /// 退款业务占⽤本⽀付单的⾦额
        /// </summary>
        public decimal RefundableAmount { get; set; }
    }

    public class RefundWaresInfoModel
    {
        public string SkuId { get; set; }

        public string SkuName { get; set; }

        public int WareNumber { get; set; }
    }
}
