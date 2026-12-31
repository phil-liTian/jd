using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberQuest
{
    public class MemberQuestClearRequest : RequestModel, ISearchKey
    {
        public long PlanID { get; set; }
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string Mobile { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},planid:{PlanID}";
        }
    }
}
