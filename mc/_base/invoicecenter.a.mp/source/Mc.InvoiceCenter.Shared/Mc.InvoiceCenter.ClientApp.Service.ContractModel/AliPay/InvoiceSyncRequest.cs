using Mc.InvoiceCenter.Enum;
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
    public class InvoiceSyncRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string UserID { get; set; }

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 开票ID(开票平台返回)
        /// </summary>
        public string InvoiceID { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// 开票业务单号
        /// </summary>
        public string BusinessOrderNo { get; set; }

        /// <summary>
        /// 业务编号
        /// </summary>
        public string Busnumber { get; set; }
    }
}
