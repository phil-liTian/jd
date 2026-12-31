using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth
{
    /// <summary>
    /// 组织信息同步
    /// </summary>
    public class SyncOrgRequest : RequestModel
    {
        public List<SyncOrgModel> OrgList { get; set; }
    }


    public class SyncOrgModel
    {
        /// <summary>
        /// 组织ID
        /// </summary>
        public string OrgID { get; set; }

        /// <summary>
        /// 组织名称
        /// </summary>
        public string OrgName { get; set; }
    }
}
