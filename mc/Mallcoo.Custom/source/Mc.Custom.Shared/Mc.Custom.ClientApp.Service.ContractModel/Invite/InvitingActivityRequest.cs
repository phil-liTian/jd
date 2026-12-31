using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Invite
{
    public class InvitingActivityRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long? InviteID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},inviteid:{InviteID}";
        }
    }

}
