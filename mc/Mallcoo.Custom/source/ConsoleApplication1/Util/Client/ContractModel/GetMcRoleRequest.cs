using MallCoo.CustomApi.Helper.Base;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MallCoo.CustomApi.Helper.MPUser.ContractModel
{
    public class GetMcRoleRequest: BaseRequest
    {
        /// <summary>
        /// 项目ID(联登中心项目ID)
        /// </summary>
        public long ProjectConfigID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIdList { get; set; }
    }
}
