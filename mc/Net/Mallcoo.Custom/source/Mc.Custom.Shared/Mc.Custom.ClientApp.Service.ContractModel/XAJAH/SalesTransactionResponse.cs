using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XAJAH
{
    /// <summary>
    /// 西安 静安荟 电商数据同步接口，返回值
    /// </summary>
    public class SalesTransactionResponse
    {
        /// <summary>
        /// 
        /// </summary>
        public string elapsedTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int errorCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string errorMessage { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string salesDocNo { get; set; }
    }
}
