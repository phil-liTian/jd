using Raven.Rpc.IContractModel;
using System.Runtime.Serialization;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    public class PtCommonRequest : RequestModel
    {
        /// <summary>
        /// 平台编码
        /// </summary>
        public string platformCode { get; set; }
        /// <summary>
        /// 加密类型
        /// </summary>
        public string signType { get; set; }
        /// <summary>
        /// 签名串
        /// </summary>
        public string sign { get; set; }
        public string format { get; set; }
        public string timestamp { get; set; }
        public string version { get; set; }
        public string serialNo { get; set; }
        /// <summary>
        /// 业务报文内容
        /// </summary>
        public string content { get; set; }
    }

    [DataContract]
    public class PtCommonResponse : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        [DataMember(Name = "m")]
        public override int Code { get; set; } = 1;
        [DataMember]
        public string code { get; set; }
        [DataMember]
        public string msg { get; set; }
        [DataMember]
        public string sign { get; set; }
        [DataMember]
        public string serialNo { get; set; }
        [DataMember]
        public string content { get; set; }
    }



    public class CompanyNotifyModel
    {
        /// <summary>
        /// 纳税识别号
        /// </summary>
        public string taxpayerNum { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string enterpriseName { get; set; }
        /// <summary>
        /// 平台编码
        /// </summary>
        public string platformCode { get; set; }
        /// <summary>
        /// 注册码
        /// </summary>
        public string registrationCode { get; set; }
        /// <summary>
        /// 授权码
        /// </summary>
        public string authorizationCode { get; set; }
    }

    public class CompanyNotifyResponse
    {
        public bool issuccess { get; set; }
        public string msg { get; set; }
        public CompanyNotifyModel content { get; set; }

        public PtCommonResponse res { get; set; }
    }

    public class InvoiceNotifyResponse
    {
        public bool issuccess { get; set; }
        public string msg { get; set; }
        public InvoiceNotifyModel content { get; set; }

        public PtCommonResponse res { get; set; }
    }
    public class InvoiceNotifyModel
    {
        /// <summary>
        /// 纳税人识别号
        /// </summary>
        public string taxpayerNum { get; set; }
        /// <summary>
        /// invoiceReqSerialNo
        /// </summary>
        public string invoiceReqSerialNo { get; set; }
        /// <summary>
        /// 发票代码
        /// </summary>
        public string invoiceCode { get; set; }
        /// <summary>
        /// 发票号码
        /// </summary>
        public string invoiceNo { get; set; }
        /// <summary>
        /// 开票日期
        /// </summary>
        public string invoiceDate { get; set; }
        /// <summary>
        /// 1 蓝票 2:红票
        /// </summary>
        public string invoiceType { get; set; }

        public string invoicePdf { get; set; }
        public string downloadUrl { get; set; }
    }
}
