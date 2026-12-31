using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel.AliPay
{
    /// <summary>
    /// 
    /// </summary>
    public class QueryInvoiceTitleResponse : ResponseModel<InvoiceTitleModel>
    {
        /// <summary>
        /// 
        /// </summary>
        public QueryInvoiceTitleResponse()
        {
            Code = 1;
            Data = new InvoiceTitleModel();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class InvoiceTitleModel
    {
        /// <summary>
        /// 是否默认 可选值： false：非默认 true：默认抬头
        /// </summary>
        public bool IsDefault { get; set; }
        /// <summary>
        ///     支付宝用户登录名（脱敏后登录名） 该字段输出接口只限 alipay.ebpp.invoice.title.dynamic.get
        /// </summary>
        public string LogonId { get; set; }
        /// <summary>
        ///  开户行账号
        /// </summary>
        public string OpenBankAccount { get; set; }
        /// <summary>
        /// 开户行
        /// </summary>
        public string OpenBankName { get; set; }
        /// <summary>
        /// 纳税人识别号
        /// </summary>
        public string TaxRegisterNo { get; set; }
        /// <summary>
        /// 发票抬头名称
        /// </summary>
        public string TitleName { get; set; }
        /// <summary>
        /// 发票类型 可选值： PERSONAL（个人抬头） CORPORATION（公司抬头）
        /// </summary>
        public string TitleType { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string UserAddress { get; set; }
        /// <summary>
        /// 用户邮箱
        /// </summary>
        public string UserEmail { get; set; }
        /// <summary>
        /// 支付宝用户id 说明：动态码获取抬头时接口（alipay.ebpp.invoice.title.dynamic.get ）用户id返回结果为加密后密文 其他情况用户id来源于用户授权
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 联系电话，支持手机和固话两种格式
        /// </summary>
        public string UserMobile { get; set; }
    }
}
