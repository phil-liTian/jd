using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class InvokeMethodModel
    {

    }

    public class InvokeMethodRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 方法名称
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 调用参数
        /// </summary>
        public List<string> RequestParams { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{Method}";
        }
    }

    public class InvokeMethodResponse : ResponseModel<string>
    {

    }
}
