using Mc.Custom.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Invite
{
    public class InviteWaitRewardRecordRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long? UID { get; set; }
        public long? InviteUID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
}
