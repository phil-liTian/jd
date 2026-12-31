using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class GrantReductionRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UUID,非登录用户标识
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// UID,登录用户ID
        /// </summary>
        public long UID { get; set; }


        public string GetSearchKey()
        {
            return $"{MallID}_{UUID}_{UID}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GrantReductionModel
    {
        /// <summary>
        /// 唯一码
        /// </summary>
        public string ID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GrantReductionResponse : ResponseModel<GrantReductionModel>
    {

    }
}
