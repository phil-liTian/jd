using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.NY
{
    /// <summary>
    /// 
    /// </summary>
    public class NYSalesOfFlowNORequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public string ShopsID { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string FlowNO { get; set; }
        /// <summary>
        /// 销售时间
        /// </summary>
        public string SalesTime { get; set; }
    }

   /// <summary>
   /// 
   /// </summary>
    public class NYSalesOfFlowNOResponse : ResponseModel<NYSalesOfFlowNOModel>
    {

    }
    /// <summary>
    /// 返回参数
    /// </summary>
    public class NYSalesOfFlowNOModel
    {
        /// <summary>
        /// 返回编码 0成功
        /// </summary>
        public string returnCode { get; set; }
        /// <summary>
        /// 返回文字信息
        /// </summary>
        public string errorMsg { get; set; }
    }
}
