using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel.O_
{
    /// <summary>
    /// O+ 开票回调请求
    /// </summary>
    public class InvoiceBackModel : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string orderNo { get; set; }
        /// <summary>
        /// 发票文件下载地址
        /// </summary>
        public string receiptImgUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string receiptCode { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class InvoiceBackResponse : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 
        /// </summary>
        public InvoiceBackResponse()
        {
            code = "000";
            Code = 1;
        }
        /// <summary>
        /// 
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string msg { get; set; }
    }
}
