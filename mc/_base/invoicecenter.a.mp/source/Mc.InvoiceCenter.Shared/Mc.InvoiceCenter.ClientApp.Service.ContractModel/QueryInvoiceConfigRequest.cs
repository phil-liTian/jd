using Mc.InvoiceCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询开票配置--发票接受方式--请求
    /// </summary>
    public class QueryInvoiceConfigRequest : BaseRequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType BusinessType { get; set; }
        /// <summary>
        /// 业务编号
        /// </summary>
        public string Busnumber { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
    }

    /// <summary>
    /// 查询开票配置--发票接受方式--返回
    /// </summary>
    public class QueryInvoiceConfigResponse : ResponseModel<InvoiceConfigModel>
    {
        /// <summary>
        /// 
        /// </summary>
        public QueryInvoiceConfigResponse()
        {
            Data = new InvoiceConfigModel();
            Code = 1;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class InvoiceConfigModel
    {
        /// <summary>
        /// 邮箱
        /// </summary>
        public bool Email { get; set; }
        /// <summary>
        /// 短信
        /// </summary>
        public bool SMS { get; set; }
        /// <summary>
        /// 微信
        /// </summary>
        public bool WeChat { get; set; }
        /// <summary>
        /// 支付宝
        /// </summary>
        public bool Alipay { get; set; }
    }
}
