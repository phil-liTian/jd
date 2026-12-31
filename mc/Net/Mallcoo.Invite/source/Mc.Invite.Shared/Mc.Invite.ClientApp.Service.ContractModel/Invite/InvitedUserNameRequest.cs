using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    public class InvitedUserNameRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long InvitedUID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},inviteduid:{InvitedUID}";
        }
    }
}
