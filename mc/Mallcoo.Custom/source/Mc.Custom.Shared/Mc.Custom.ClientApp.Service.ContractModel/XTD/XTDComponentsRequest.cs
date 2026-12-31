using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 获取组件的请求体
    /// </summary>
    public class XTDComponentsRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 组件Code=>不传的情况返回所有
        /// </summary>
        public List<string> ComponentCodes { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 获取单个组件的请求体
    /// </summary>
    public class XTDComponentsItemRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 组件Code
        /// </summary>
        public string ComponentCode { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
