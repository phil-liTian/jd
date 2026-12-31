using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class ProjectConfigModel
    {
        /// <summary>
        /// 商场ID列表
        /// </summary>
        public List<long> MallIDList { get; set; }

        public long ProjectConfigID { get; set; }
    }

    public class GetProjectConfigRequest : RequestModel
    {
        public long MallID { get; set; }
    }

    public class GetProjectConfigResponse : ResponseModel<ProjectConfigModel> { }
}
