using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.MP
{
    public class PermissionsRequest : RequestModel
    {
        public List<string> Permissions { get; set; }
    }

    public class CheckPermissionsResponse : ResponseModel<IEnumerable<CheckPermissionsModel>> { }

    public class CheckPermissionsModel
    {
    }
}
