using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth
{
    /// <summary>
    /// 按条件查询
    /// </summary>
    public class QueryMallRelationsRequest : RequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public string PrjID { get; set; }
    }

    /// <summary>
    /// 映射
    /// </summary>
    public class MallRelationsModel
    {
        /// <summary>
        /// 外部项目id
        /// </summary>
        public string OuterPrjID { get; set; }

        /// <summary>
        /// 猫酷
        /// </summary>
        public long MallID { get; set; }
    }
}
