using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 添加模板
    /// </summary>
    public class AddVIPConfigTemplateRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; } = 0;
        /// <summary>
        /// code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Value { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
